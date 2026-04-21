using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Text;
using System.Text.Json;
using ESixSharp.Application.Configuration;
using ESixSharp.Domain.Enums;
using ESixSharp.Infrastructure.Http.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ESixSharp.Infrastructure.Http;

public class E621HttpClient
{
    private const int SafePrimaryAttemptCount = 3;
    private const int SafePopularFallbackLimit = 200;

    private readonly HttpClient _httpClient;
    private readonly RateLimiter _rateLimiter;
    private readonly E621Options _options;
    private readonly ILogger<E621HttpClient> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public E621HttpClient(HttpClient httpClient, IOptions<E621Options> options, ILogger<E621HttpClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
        _rateLimiter = new RateLimiter(_options.MaxRequestsPerSecond);

        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(_options.UserAgent);

        ConfigureAuthHeader();
    }

    public async Task<PostsResponse> GetPostsAsync(string tags, int limit, int page, ApiSiteVariant apiSiteVariant, CancellationToken cancellationToken)
    {
        EnsureAuthenticated();

        if (apiSiteVariant == ApiSiteVariant.Safe)
        {
            var safeUrl = BuildPostsUrl(ApiSiteVariant.Safe, tags, limit, page);
            var fallbackUrl = BuildPostsUrl(ApiSiteVariant.UnsafeNsfw, EnsureSafeRatingTag(tags), limit, page);
            return await ExecuteSafeFallbackAsync("post search", safeUrl, fallbackUrl, cancellationToken);
        }

        return await SendPostsRequestAsync(BuildPostsUrl(apiSiteVariant, tags, limit, page), cancellationToken);
    }

    public async Task<PostsResponse> GetPopularPostsAsync(DateOnly? date, string scale, ApiSiteVariant apiSiteVariant, CancellationToken cancellationToken)
    {
        EnsureAuthenticated();

        if (apiSiteVariant == ApiSiteVariant.Safe)
        {
            var safeUrl = BuildPopularUrl(ApiSiteVariant.Safe, date, scale);
            var fallbackUrl = BuildPostsUrl(ApiSiteVariant.UnsafeNsfw, BuildSafePopularFallbackTags(date), SafePopularFallbackLimit, 1);
            return await ExecuteSafeFallbackAsync("popular posts", safeUrl, fallbackUrl, cancellationToken);
        }

        return await SendPostsRequestAsync(BuildPopularUrl(apiSiteVariant, date, scale), cancellationToken);
    }

    public async Task<List<TagDto>> GetTagsAsync(string namePattern, string order, int? category, int limit, int page, CancellationToken cancellationToken)
    {
        EnsureAuthenticated();
        await _rateLimiter.WaitAsync(cancellationToken);
        var path = $"/tags.json?search[name_matches]={Uri.EscapeDataString(namePattern)}&search[order]={Uri.EscapeDataString(order)}&limit={limit}&page={page}";
        if (category.HasValue)
            path += $"&search[category]={category.Value}";
        var url = BuildUrl(ApiSiteVariant.UnsafeNsfw, path);
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<TagDto>>(JsonOptions, cancellationToken)
            ?? [];
    }

    public async Task<WikiPageDto?> GetWikiPageAsync(string title, CancellationToken cancellationToken)
    {
        EnsureAuthenticated();
        await _rateLimiter.WaitAsync(cancellationToken);
        var url = BuildUrl(ApiSiteVariant.UnsafeNsfw, $"/wiki_pages/{Uri.EscapeDataString(title)}.json");
        var response = await _httpClient.GetAsync(url, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        if (!response.IsSuccessStatusCode)
            throw await CreateRequestExceptionAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<WikiPageDto>(JsonOptions, cancellationToken);
    }

    public async Task<List<CommentDto>> GetCommentsAsync(int postId, int limit, ApiSiteVariant apiSiteVariant, CancellationToken cancellationToken)
    {
        EnsureAuthenticated();

        if (apiSiteVariant == ApiSiteVariant.Safe)
        {
            var safeUrl = BuildCommentsUrl(ApiSiteVariant.Safe, postId, limit);
            var fallbackUrl = BuildCommentsUrl(ApiSiteVariant.UnsafeNsfw, postId, limit);
            return await ExecuteSafeCommentsFallbackAsync(safeUrl, fallbackUrl, cancellationToken);
        }

        return await SendCommentsRequestAsync(BuildCommentsUrl(apiSiteVariant, postId, limit), cancellationToken);
    }

    private async Task<List<CommentDto>> ExecuteSafeCommentsFallbackAsync(
        string originalUrl,
        string fallbackUrl,
        CancellationToken cancellationToken)
    {
        HttpRequestException? lastPrimaryFailure = null;

        for (var attempt = 1; attempt <= SafePrimaryAttemptCount; attempt++)
        {
            try
            {
                return await SendCommentsRequestAsync(originalUrl, cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                lastPrimaryFailure = ex;
                _logger.LogWarning(
                    ex,
                    "SAFE comments attempt {Attempt}/{MaxAttempts} via {SafeHost} failed. Falling back only after the final retry.",
                    attempt,
                    SafePrimaryAttemptCount,
                    ApiSiteBaseUrls.Safe);
            }
        }

        _logger.LogWarning(
            "SAFE comments exhausted {MaxAttempts} attempts via {SafeHost}. Switching to fallback query on {FallbackHost} using the same post id.",
            SafePrimaryAttemptCount,
            ApiSiteBaseUrls.Safe,
            ApiSiteBaseUrls.UnsafeNsfw);

        try
        {
            return await SendCommentsRequestAsync(fallbackUrl, cancellationToken);
        }
        catch (HttpRequestException fallbackException)
        {
            throw CreateSafeFallbackFailureException("comments lookup", lastPrimaryFailure, fallbackException);
        }
    }

    private async Task<List<CommentDto>> SendCommentsRequestAsync(string url, CancellationToken cancellationToken)
    {
        await _rateLimiter.WaitAsync(cancellationToken);

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateRequestExceptionAsync(response, cancellationToken);
        }

        return await response.Content.ReadFromJsonAsync<List<CommentDto>>(JsonOptions, cancellationToken)
            ?? [];
    }

    private string BuildCommentsUrl(ApiSiteVariant apiSiteVariant, int postId, int limit)
    {
        return BuildUrl(apiSiteVariant, $"/comments.json?group_by=comment&search[post_id]={postId}&limit={limit}");
    }

    private void ConfigureAuthHeader()
    {
        if (HasAuthentication())
        {
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.Username}:{_options.ApiKey}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        }
    }

    private void EnsureAuthenticated()
    {
        if (HasAuthentication())
            return;

        throw new InvalidOperationException(
            "E621 authentication is required before making requests. Configure E621:Username and E621:ApiKey via user secrets or environment variables.");
    }

    private bool HasAuthentication()
    {
        return !string.IsNullOrWhiteSpace(_options.Username) && !string.IsNullOrWhiteSpace(_options.ApiKey);
    }

    private async Task<PostsResponse> ExecuteSafeFallbackAsync(
        string operationName,
        string originalUrl,
        string fallbackUrl,
        CancellationToken cancellationToken)
    {
        HttpRequestException? lastPrimaryFailure = null;

        for (var attempt = 1; attempt <= SafePrimaryAttemptCount; attempt++)
        {
            try
            {
                return await SendPostsRequestAsync(originalUrl, cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                lastPrimaryFailure = ex;
                _logger.LogWarning(
                    ex,
                    "SAFE {OperationName} attempt {Attempt}/{MaxAttempts} via {SafeHost} failed. Falling back only after the final retry.",
                    operationName,
                    attempt,
                    SafePrimaryAttemptCount,
                    ApiSiteBaseUrls.Safe);
            }
        }

        _logger.LogWarning(
            "SAFE {OperationName} exhausted {MaxAttempts} attempts via {SafeHost}. Switching to fallback query on {FallbackHost}.",
            operationName,
            SafePrimaryAttemptCount,
            ApiSiteBaseUrls.Safe,
            ApiSiteBaseUrls.UnsafeNsfw);

        try
        {
            return await SendPostsRequestAsync(fallbackUrl, cancellationToken);
        }
        catch (HttpRequestException fallbackException)
        {
            throw CreateSafeFallbackFailureException(operationName, lastPrimaryFailure, fallbackException);
        }
    }

    private async Task<PostsResponse> SendPostsRequestAsync(string url, CancellationToken cancellationToken)
    {
        await _rateLimiter.WaitAsync(cancellationToken);

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateRequestExceptionAsync(response, cancellationToken);
        }

        return await response.Content.ReadFromJsonAsync<PostsResponse>(JsonOptions, cancellationToken)
            ?? new PostsResponse();
    }

    private async Task<HttpRequestException> CreateRequestExceptionAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        var host = response.RequestMessage?.RequestUri?.Host ?? "remote host";
        var endpoint = response.RequestMessage?.RequestUri?.AbsolutePath ?? "unknown endpoint";
        var statusText = $"{(int)response.StatusCode} {response.ReasonPhrase}";

        string message;
        if (IsCloudflareChallenge(response, responseBody))
        {
            message = $"API request to {host}{endpoint} was blocked by a Cloudflare challenge ({statusText}).";
        }
        else
        {
            var bodySnippet = ExtractBodySnippet(responseBody);
            message = string.IsNullOrWhiteSpace(bodySnippet)
                ? $"API request to {host}{endpoint} failed with status {statusText}."
                : $"API request to {host}{endpoint} failed with status {statusText}. Response snippet: {bodySnippet}";
        }

        return new HttpRequestException(message, null, response.StatusCode);
    }

    private static bool IsCloudflareChallenge(HttpResponseMessage response, string responseBody)
    {
        var cfMitigated = response.Headers.TryGetValues("Cf-Mitigated", out var mitigatedValues)
            && mitigatedValues.Any(value => value.Contains("challenge", StringComparison.OrdinalIgnoreCase));
        var serverIsCloudflare = response.Headers.Server.Any(value => value.Product?.Name?.Contains("cloudflare", StringComparison.OrdinalIgnoreCase) == true)
            || response.Headers.TryGetValues("Server", out var serverValues)
                && serverValues.Any(value => value.Contains("cloudflare", StringComparison.OrdinalIgnoreCase));
        var bodyMentionsChallenge = responseBody.Contains("Just a moment", StringComparison.OrdinalIgnoreCase)
            || responseBody.Contains("cf-challenge", StringComparison.OrdinalIgnoreCase)
            || responseBody.Contains("cloudflare", StringComparison.OrdinalIgnoreCase);

        return cfMitigated || serverIsCloudflare && bodyMentionsChallenge;
    }

    private static string ExtractBodySnippet(string responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
            return string.Empty;

        var normalized = Regex.Replace(responseBody, "\\s+", " ").Trim();
        return normalized.Length <= 180 ? normalized : normalized[..180] + "...";
    }

    private static HttpRequestException CreateSafeFallbackFailureException(
        string operationName,
        HttpRequestException? primaryException,
        HttpRequestException fallbackException)
    {
        var primaryMessage = primaryException?.Message ?? "Unknown SAFE endpoint failure.";
        var fallbackMessage = fallbackException.Message;

        return new HttpRequestException(
            $"SAFE {operationName} failed after {SafePrimaryAttemptCount} attempts on {ApiSiteBaseUrls.Safe} and the fallback request to {ApiSiteBaseUrls.UnsafeNsfw} also failed. Original issue: {primaryMessage} Fallback issue: {fallbackMessage}",
            fallbackException,
            fallbackException.StatusCode ?? primaryException?.StatusCode);
    }

    private static string EnsureSafeRatingTag(string tags)
    {
        var normalized = Regex.Replace(tags, @"(?<!\S)rating:[^\s]+", string.Empty, RegexOptions.IgnoreCase);
        normalized = Regex.Replace(normalized, "\\s+", " ").Trim();
        return string.IsNullOrWhiteSpace(normalized)
            ? "rating:s"
            : $"{normalized} rating:s";
    }

    private static string BuildSafePopularFallbackTags(DateOnly? date)
    {
        var tags = date.HasValue
            ? $"order:hot rating:s date:{date.Value:yyyy-MM-dd}"
            : "order:hot rating:s";

        return tags;
    }

    private string BuildPostsUrl(ApiSiteVariant apiSiteVariant, string tags, int limit, int page)
    {
        return BuildUrl(apiSiteVariant, $"/posts.json?tags={Uri.EscapeDataString(tags)}&limit={limit}&page={page}");
    }

    private string BuildPopularUrl(ApiSiteVariant apiSiteVariant, DateOnly? date, string scale)
    {
        var url = "/popular.json?";
        if (date.HasValue)
            url += $"date={date.Value:yyyy-MM-dd}&";
        url += $"scale={Uri.EscapeDataString(scale)}";
        return BuildUrl(apiSiteVariant, url);
    }

    private string BuildUrl(ApiSiteVariant apiSiteVariant, string relativePath)
    {
        return $"{ApiSiteBaseUrls.For(apiSiteVariant).TrimEnd('/')}{relativePath}";
    }
}

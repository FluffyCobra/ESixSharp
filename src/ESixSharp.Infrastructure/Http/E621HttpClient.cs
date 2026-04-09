using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ESixSharp.Application.Configuration;
using ESixSharp.Infrastructure.Http.Models;
using Microsoft.Extensions.Options;

namespace ESixSharp.Infrastructure.Http;

public class E621HttpClient
{
    private readonly HttpClient _httpClient;
    private readonly RateLimiter _rateLimiter;
    private readonly E621Options _options;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public E621HttpClient(HttpClient httpClient, IOptions<E621Options> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _rateLimiter = new RateLimiter(_options.MaxRequestsPerSecond);

        _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(_options.UserAgent);

        if (!string.IsNullOrEmpty(_options.Username) && !string.IsNullOrEmpty(_options.ApiKey))
        {
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.Username}:{_options.ApiKey}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        }
    }

    public async Task<PostsResponse> GetPostsAsync(string tags, int limit, int page, CancellationToken cancellationToken)
    {
        await _rateLimiter.WaitAsync(cancellationToken);
        var url = $"/posts.json?tags={Uri.EscapeDataString(tags)}&limit={limit}&page={page}";
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PostsResponse>(JsonOptions, cancellationToken)
            ?? new PostsResponse();
    }

    public async Task<PostsResponse> GetPopularPostsAsync(DateOnly? date, string scale, CancellationToken cancellationToken)
    {
        await _rateLimiter.WaitAsync(cancellationToken);
        var url = "/popular.json?";
        if (date.HasValue)
            url += $"date={date.Value:yyyy-MM-dd}&";
        url += $"scale={Uri.EscapeDataString(scale)}";
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PostsResponse>(JsonOptions, cancellationToken)
            ?? new PostsResponse();
    }

    public async Task<List<TagDto>> GetTagsAsync(string namePattern, string order, int? category, int limit, int page, CancellationToken cancellationToken)
    {
        await _rateLimiter.WaitAsync(cancellationToken);
        var url = $"/tags.json?search[name_matches]={Uri.EscapeDataString(namePattern)}&search[order]={Uri.EscapeDataString(order)}&limit={limit}&page={page}";
        if (category.HasValue)
            url += $"&search[category]={category.Value}";
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<TagDto>>(JsonOptions, cancellationToken)
            ?? [];
    }
}

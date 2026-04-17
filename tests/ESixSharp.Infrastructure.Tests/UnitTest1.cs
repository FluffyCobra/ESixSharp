using ESixSharp.Application.Configuration;
using ESixSharp.Domain.Enums;
using ESixSharp.Infrastructure.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text;

namespace ESixSharp.Infrastructure.Tests;

public class E621HttpClientTests
{
    [Fact]
    public async Task GetPostsAsync_WithoutCredentials_ThrowsAuthenticationError()
    {
        var client = new E621HttpClient(
            new HttpClient(),
            Options.Create(new E621Options
            {
                UserAgent = "ESixBot/1.0 (by tester on e621)",
                Username = string.Empty,
                ApiKey = string.Empty
            }),
            NullLogger<E621HttpClient>.Instance);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.GetPostsAsync("date:2026-04-08", 10, 1, ApiSiteVariant.Safe, CancellationToken.None));

        Assert.Contains("E621 authentication is required", exception.Message);
    }

    [Fact]
    public void ApiSiteBaseUrls_ReturnsOfficialHostForVariant()
    {
        Assert.Equal("https://e926.net", ApiSiteBaseUrls.For(ApiSiteVariant.Safe));
        Assert.Equal("https://e621.net", ApiSiteBaseUrls.For(ApiSiteVariant.UnsafeNsfw));
    }

    [Fact]
    public async Task GetPostsAsync_SafeVariant_RetriesOriginalEndpointThenFallsBackToE621WithRatingS()
    {
        var handler = new SequenceHttpMessageHandler(
            _ => CreateCloudflareChallengeResponse(),
            _ => CreateCloudflareChallengeResponse(),
            _ => CreateCloudflareChallengeResponse(),
            _ => CreatePostsResponse());

        var client = CreateClient(handler);

        var response = await client.GetPostsAsync("date:2026-04-08", 10, 2, ApiSiteVariant.Safe, CancellationToken.None);

        Assert.Single(response.Posts);
        Assert.Equal(4, handler.RequestUris.Count);
        Assert.All(handler.RequestUris.Take(3), uri =>
        {
            Assert.Equal("e926.net", uri.Host);
            Assert.Equal("/posts.json", uri.AbsolutePath);
        });

        var fallbackUri = handler.RequestUris[3];
        Assert.Equal("e621.net", fallbackUri.Host);
        Assert.Equal("/posts.json", fallbackUri.AbsolutePath);
        var decodedQuery = Uri.UnescapeDataString(fallbackUri.Query);
        Assert.Contains("date:2026-04-08", decodedQuery);
        Assert.Contains("rating:s", decodedQuery);
        Assert.Contains("limit=10", fallbackUri.Query);
        Assert.Contains("page=2", fallbackUri.Query);
    }

    [Fact]
    public async Task GetPopularPostsAsync_SafeVariant_RetriesOriginalEndpointThenFallsBackToOrderHotRatingS()
    {
        var handler = new SequenceHttpMessageHandler(
            _ => CreateCloudflareChallengeResponse(),
            _ => CreateCloudflareChallengeResponse(),
            _ => CreateCloudflareChallengeResponse(),
            _ => CreatePostsResponse());

        var client = CreateClient(handler);

        var response = await client.GetPopularPostsAsync(null, "day", ApiSiteVariant.Safe, CancellationToken.None);

        Assert.Single(response.Posts);
        Assert.Equal(4, handler.RequestUris.Count);
        Assert.All(handler.RequestUris.Take(3), uri =>
        {
            Assert.Equal("e926.net", uri.Host);
            Assert.Equal("/popular.json", uri.AbsolutePath);
        });

        var fallbackUri = handler.RequestUris[3];
        Assert.Equal("e621.net", fallbackUri.Host);
        Assert.Equal("/posts.json", fallbackUri.AbsolutePath);
        var decodedQuery = Uri.UnescapeDataString(fallbackUri.Query);
        Assert.Contains("order:hot", decodedQuery);
        Assert.Contains("rating:s", decodedQuery);
        Assert.Contains("limit=200", fallbackUri.Query);
        Assert.Contains("page=1", fallbackUri.Query);
    }

    [Fact]
    public async Task GetPopularPostsAsync_SafeVariant_WhenFallbackFails_ThrowsCloudflareAwareMessage()
    {
        var handler = new SequenceHttpMessageHandler(
            _ => CreateCloudflareChallengeResponse(),
            _ => CreateCloudflareChallengeResponse(),
            _ => CreateCloudflareChallengeResponse(),
            _ => new HttpResponseMessage(HttpStatusCode.BadGateway)
            {
                Content = new StringContent("temporary upstream failure", Encoding.UTF8, "text/plain")
            });

        var client = CreateClient(handler);

        var exception = await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.GetPopularPostsAsync(null, "day", ApiSiteVariant.Safe, CancellationToken.None));

        Assert.Contains("Cloudflare", exception.Message);
        Assert.Contains("fallback", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

        [Fact]
        public async Task GetCommentsAsync_UsesCommentsEndpointAndParsesPayload()
        {
            var handler = new SequenceHttpMessageHandler(_ => CreateCommentsResponse());

            var client = CreateClient(handler);

            var response = await client.GetCommentsAsync(123, 20, ApiSiteVariant.Safe, CancellationToken.None);

            Assert.Single(response);
            Assert.Equal(17, response[0].Id);
            Assert.Equal("tester", response[0].CreatorName);

            var requestUri = Assert.Single(handler.RequestUris);
            Assert.Equal("e926.net", requestUri.Host);
            Assert.Equal("/comments.json", requestUri.AbsolutePath);
            var decodedQuery = Uri.UnescapeDataString(requestUri.Query);
            Assert.Contains("group_by=comment", decodedQuery);
            Assert.Contains("search[post_id]=123", decodedQuery);
            Assert.Contains("limit=20", decodedQuery);
        }

        [Fact]
        public async Task GetCommentsAsync_SafeVariant_RetriesOriginalEndpointThenFallsBackToE621UsingSamePostId()
        {
            var handler = new SequenceHttpMessageHandler(
                _ => CreateCloudflareChallengeResponse(),
                _ => CreateCloudflareChallengeResponse(),
                _ => CreateCloudflareChallengeResponse(),
                _ => CreateCommentsResponse());

            var client = CreateClient(handler);

            var response = await client.GetCommentsAsync(123, 20, ApiSiteVariant.Safe, CancellationToken.None);

            Assert.Single(response);
            Assert.Equal(4, handler.RequestUris.Count);
            Assert.All(handler.RequestUris.Take(3), uri =>
            {
                Assert.Equal("e926.net", uri.Host);
                Assert.Equal("/comments.json", uri.AbsolutePath);
            });

            var fallbackUri = handler.RequestUris[3];
            Assert.Equal("e621.net", fallbackUri.Host);
            Assert.Equal("/comments.json", fallbackUri.AbsolutePath);
            var decodedQuery = Uri.UnescapeDataString(fallbackUri.Query);
            Assert.Contains("group_by=comment", decodedQuery);
            Assert.Contains("search[post_id]=123", decodedQuery);
            Assert.Contains("limit=20", decodedQuery);
        }

    private static E621HttpClient CreateClient(HttpMessageHandler handler)
    {
        return new E621HttpClient(
            new HttpClient(handler),
            Options.Create(new E621Options
            {
                UserAgent = "ESixBot/1.0 (by tester on e621)",
                Username = "tester",
                ApiKey = "secret",
                MaxRequestsPerSecond = 1000
            }),
            NullLogger<E621HttpClient>.Instance);
    }

    private static HttpResponseMessage CreateCloudflareChallengeResponse()
    {
        var response = new HttpResponseMessage(HttpStatusCode.Forbidden)
        {
            Content = new StringContent("<html><title>Just a moment...</title></html>", Encoding.UTF8, "text/html")
        };
        response.Headers.TryAddWithoutValidation("Cf-Mitigated", "challenge");
        response.Headers.TryAddWithoutValidation("Server", "cloudflare");
        return response;
    }

    private static HttpResponseMessage CreatePostsResponse()
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""
                {
                  "posts": [
                    {
                      "id": 123,
                      "tags": {
                        "general": ["dragon"]
                      },
                      "file": {
                        "url": "https://example.com/123.jpg"
                      }
                    }
                  ]
                }
                """, Encoding.UTF8, "application/json")
        };
    }

        private static HttpResponseMessage CreateCommentsResponse()
        {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                        Content = new StringContent(
                                """
                                [
                                    {
                                        "id": 17,
                                        "post_id": 123,
                                        "body": "first comment",
                                        "creator_name": "tester",
                                        "created_at": "2026-04-16T10:00:00Z",
                                        "score": 5,
                                        "is_hidden": false
                                    }
                                ]
                                """,
                                Encoding.UTF8,
                                "application/json")
                };
        }

    private sealed class SequenceHttpMessageHandler(params Func<HttpRequestMessage, HttpResponseMessage>[] responses) : HttpMessageHandler
    {
        private readonly Queue<Func<HttpRequestMessage, HttpResponseMessage>> _responses = new(responses);

        public List<Uri> RequestUris { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_responses.Count == 0)
                throw new InvalidOperationException("No more queued responses are available for this test.");

            RequestUris.Add(request.RequestUri!);
            var response = _responses.Dequeue().Invoke(request);
            response.RequestMessage = request;
            return Task.FromResult(response);
        }
    }
}
using ESixSharp.Application.Configuration;
using ESixSharp.Infrastructure.Http;
using Microsoft.Extensions.Options;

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
                ApiKey = string.Empty,
                BaseUrl = "https://e621.net"
            }));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.GetPostsAsync("date:2026-04-08", 10, 1, CancellationToken.None));

        Assert.Contains("E621 authentication is required", exception.Message);
    }
}
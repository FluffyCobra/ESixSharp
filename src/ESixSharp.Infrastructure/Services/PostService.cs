using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;
using ESixSharp.Domain.Interfaces;
using ESixSharp.Infrastructure.Http;
using ESixSharp.Infrastructure.Http.Mapping;

namespace ESixSharp.Infrastructure.Services;

public class PostService : IPostSearchService
{
    private readonly E621HttpClient _client;

    public PostService(E621HttpClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<Post>> SearchPostsAsync(string tags, int limit = 75, int page = 1, ApiSiteVariant apiSiteVariant = ApiSiteVariant.Safe, CancellationToken cancellationToken = default)
    {
        var response = await _client.GetPostsAsync(tags, limit, page, apiSiteVariant, cancellationToken);
        return response.Posts.Select(PostMapper.ToDomain).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Post>> GetPopularPostsAsync(DateOnly? date = null, string scale = "day", ApiSiteVariant apiSiteVariant = ApiSiteVariant.Safe, CancellationToken cancellationToken = default)
    {
        var response = await _client.GetPopularPostsAsync(date, scale, apiSiteVariant, cancellationToken);
        return response.Posts.Select(PostMapper.ToDomain).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Post>> SearchAllPostsAsync(string tags, int maxPages = 750, ApiSiteVariant apiSiteVariant = ApiSiteVariant.Safe, CancellationToken cancellationToken = default)
    {
        var allPosts = new List<Post>();
        const int limit = 320;

        for (int page = 1; page <= maxPages; page++)
        {
            var response = await _client.GetPostsAsync(tags, limit, page, apiSiteVariant, cancellationToken);
            var posts = response.Posts.Select(PostMapper.ToDomain).ToList();

            if (posts.Count == 0)
                break;

            allPosts.AddRange(posts);

            if (posts.Count < limit)
                break;
        }

        return allPosts.AsReadOnly();
    }
}

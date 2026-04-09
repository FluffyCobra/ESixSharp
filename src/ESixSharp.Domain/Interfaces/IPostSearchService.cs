using ESixSharp.Domain.Entities;

namespace ESixSharp.Domain.Interfaces;

public interface IPostSearchService
{
    Task<IReadOnlyList<Post>> SearchPostsAsync(string tags, int limit = 75, int page = 1, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Post>> GetPopularPostsAsync(DateOnly? date = null, string scale = "day", CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Post>> SearchAllPostsAsync(string tags, int maxPages = 750, CancellationToken cancellationToken = default);
}

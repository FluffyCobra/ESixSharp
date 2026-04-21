using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;

namespace ESixSharp.Domain.Interfaces;

public interface IPostSearchService
{
    Task<IReadOnlyList<Post>> SearchPostsAsync(string tags, int limit = 75, int page = 1, ApiSiteVariant apiSiteVariant = ApiSiteVariant.Safe, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Post>> GetPopularPostsAsync(DateOnly? date = null, string scale = "day", ApiSiteVariant apiSiteVariant = ApiSiteVariant.Safe, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Post>> SearchAllPostsAsync(string tags, int maxPages = 750, ApiSiteVariant apiSiteVariant = ApiSiteVariant.Safe, CancellationToken cancellationToken = default);
}

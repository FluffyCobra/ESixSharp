using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;

namespace ESixSharp.Domain.Interfaces;

public interface IPostDetailsService
{
    Task<IReadOnlyList<PostComment>> GetCommentsAsync(int postId, int limit = 20, ApiSiteVariant apiSiteVariant = ApiSiteVariant.Safe, CancellationToken cancellationToken = default);
}
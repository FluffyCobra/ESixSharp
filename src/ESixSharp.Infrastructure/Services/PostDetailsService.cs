using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;
using ESixSharp.Domain.Interfaces;
using ESixSharp.Infrastructure.Http;
using ESixSharp.Infrastructure.Http.Mapping;

namespace ESixSharp.Infrastructure.Services;

public sealed class PostDetailsService : IPostDetailsService
{
    private readonly E621HttpClient _client;

    public PostDetailsService(E621HttpClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<PostComment>> GetCommentsAsync(int postId, int limit = 20, ApiSiteVariant apiSiteVariant = ApiSiteVariant.Safe, CancellationToken cancellationToken = default)
    {
        var comments = await _client.GetCommentsAsync(postId, limit, apiSiteVariant, cancellationToken);
        return comments.Select(CommentMapper.ToDomain).ToList().AsReadOnly();
    }
}
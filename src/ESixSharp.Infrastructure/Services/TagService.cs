using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;
using ESixSharp.Domain.Interfaces;
using ESixSharp.Infrastructure.Http;
using ESixSharp.Infrastructure.Http.Mapping;

namespace ESixSharp.Infrastructure.Services;

public class TagService : ITagSearchService
{
    private readonly E621HttpClient _client;

    public TagService(E621HttpClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<Tag>> SearchTagsAsync(string namePattern, string order = "count", TagCategory? category = null, int limit = 75, int page = 1, CancellationToken cancellationToken = default)
    {
        int? categoryInt = category.HasValue ? (int)category.Value : null;
        var dtos = await _client.GetTagsAsync(namePattern, order, categoryInt, limit, page, cancellationToken);
        return dtos.Select(TagMapper.ToDomain).ToList().AsReadOnly();
    }
}

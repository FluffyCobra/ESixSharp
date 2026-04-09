using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;

namespace ESixSharp.Domain.Interfaces;

public interface ITagSearchService
{
    Task<IReadOnlyList<Tag>> SearchTagsAsync(string namePattern, string order = "count", TagCategory? category = null, int limit = 75, int page = 1, CancellationToken cancellationToken = default);
}

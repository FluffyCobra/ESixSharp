using ESixSharp.Domain.Entities;

namespace ESixSharp.Domain.Interfaces;

public interface IWikiPageService
{
    Task<WikiPage?> GetWikiPageAsync(string title, CancellationToken cancellationToken = default);
}

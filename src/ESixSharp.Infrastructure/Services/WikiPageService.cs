using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Interfaces;
using ESixSharp.Infrastructure.Http;
using ESixSharp.Infrastructure.Http.Mapping;

namespace ESixSharp.Infrastructure.Services;

public class WikiPageService : IWikiPageService
{
    private readonly E621HttpClient _client;

    public WikiPageService(E621HttpClient client)
    {
        _client = client;
    }

    public async Task<WikiPage?> GetWikiPageAsync(string title, CancellationToken cancellationToken = default)
    {
        var dto = await _client.GetWikiPageAsync(title, cancellationToken);
        return dto is null ? null : WikiPageMapper.ToDomain(dto);
    }
}

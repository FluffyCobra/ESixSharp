using ESixSharp.Domain.Entities;

namespace ESixSharp.Domain.Interfaces;

public interface ITagAggregator
{
    IReadOnlyList<TagCount> ExtractTagCounts(IEnumerable<Post> posts);
}

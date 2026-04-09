using ESixSharp.Domain.Entities;

namespace ESixSharp.Application.Services;

public class TagAggregator : Domain.Interfaces.ITagAggregator
{
    public IReadOnlyList<TagCount> ExtractTagCounts(IEnumerable<Post> posts)
    {
        var tagCounts = new Dictionary<string, (int Count, string? Category)>();

        foreach (var post in posts)
        {
            AggregateCategory(tagCounts, post.Tags.General, "general");
            AggregateCategory(tagCounts, post.Tags.Artist, "artist");
            AggregateCategory(tagCounts, post.Tags.Character, "character");
            AggregateCategory(tagCounts, post.Tags.Copyright, "copyright");
            AggregateCategory(tagCounts, post.Tags.Species, "species");
            AggregateCategory(tagCounts, post.Tags.Meta, "meta");
            AggregateCategory(tagCounts, post.Tags.Lore, "lore");
            AggregateCategory(tagCounts, post.Tags.Invalid, "invalid");
        }

        return tagCounts
            .Select(kvp => new TagCount
            {
                TagName = kvp.Key,
                Count = kvp.Value.Count,
                Category = kvp.Value.Category
            })
            .OrderByDescending(tc => tc.Count)
            .ToList()
            .AsReadOnly();
    }

    private static void AggregateCategory(Dictionary<string, (int Count, string? Category)> tagCounts, List<string> tags, string category)
    {
        foreach (var tag in tags)
        {
            if (tagCounts.TryGetValue(tag, out var existing))
            {
                tagCounts[tag] = (existing.Count + 1, existing.Category);
            }
            else
            {
                tagCounts[tag] = (1, category);
            }
        }
    }
}

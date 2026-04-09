using ESixSharp.Application.Services;
using ESixSharp.Domain.Entities;

namespace ESixSharp.Application.Tests;

public class TagAggregatorTests
{
    [Fact]
    public void ExtractTagCounts_AggregatesCorrectly()
    {
        var aggregator = new TagAggregator();
        var posts = new[]
        {
            new Post
            {
                Tags = new PostTags
                {
                    General = ["cat", "cute"],
                    Artist = ["artist1"],
                    Species = ["feline"]
                }
            },
            new Post
            {
                Tags = new PostTags
                {
                    General = ["cat", "fluffy"],
                    Artist = ["artist2"],
                    Species = ["feline"]
                }
            }
        };

        var result = aggregator.ExtractTagCounts(posts);

        Assert.Equal(6, result.Count);
        Assert.Equal("cat", result[0].TagName);
        Assert.Equal(2, result[0].Count);
        Assert.Equal("general", result[0].Category);
        Assert.Equal("feline", result[1].TagName);
        Assert.Equal(2, result[1].Count);
    }

    [Fact]
    public void ExtractTagCounts_EmptyPosts_ReturnsEmpty()
    {
        var aggregator = new TagAggregator();
        var result = aggregator.ExtractTagCounts(Array.Empty<Post>());
        Assert.Empty(result);
    }
}

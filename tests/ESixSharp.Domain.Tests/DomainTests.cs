using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;

namespace ESixSharp.Domain.Tests;

public class PostTagsTests
{
    [Fact]
    public void GetAllTags_ReturnsAllTagsFromAllCategories()
    {
        var tags = new PostTags
        {
            General = ["tag1", "tag2"],
            Artist = ["artist1"],
            Character = ["char1"],
            Copyright = ["copy1"],
            Species = ["species1"],
            Meta = ["meta1"],
            Lore = ["lore1"],
            Invalid = ["invalid1"]
        };

        var all = tags.GetAllTags().ToList();

        Assert.Equal(9, all.Count);
        Assert.Contains("tag1", all);
        Assert.Contains("artist1", all);
        Assert.Contains("species1", all);
    }

    [Fact]
    public void GetAllTags_EmptyTags_ReturnsEmpty()
    {
        var tags = new PostTags();
        Assert.Empty(tags.GetAllTags());
    }
}

public class RatingTests
{
    [Theory]
    [InlineData(Rating.Safe, "s")]
    [InlineData(Rating.Questionable, "q")]
    [InlineData(Rating.Explicit, "e")]
    public void ToApiValue_ReturnsCorrectString(Rating rating, string expected)
    {
        Assert.Equal(expected, rating.ToApiValue());
    }

    [Theory]
    [InlineData("s", Rating.Safe)]
    [InlineData("q", Rating.Questionable)]
    [InlineData("e", Rating.Explicit)]
    public void FromApiValue_ReturnsCorrectRating(string value, Rating expected)
    {
        Assert.Equal(expected, RatingExtensions.FromApiValue(value));
    }
}

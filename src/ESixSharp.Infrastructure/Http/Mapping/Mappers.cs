using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;
using ESixSharp.Infrastructure.Http.Models;

namespace ESixSharp.Infrastructure.Http.Mapping;

internal static class PostMapper
{
    public static Post ToDomain(PostDto dto) => new()
    {
        Id = dto.Id,
        CreatedAt = dto.CreatedAt,
        UpdatedAt = dto.UpdatedAt,
        ImageUrl = dto.Preview.Url ?? dto.Sample.Url ?? dto.File.Url ?? string.Empty,
        OriginalImageUrl = dto.File.Url ?? dto.Sample.Url ?? dto.Preview.Url ?? string.Empty,
        Rating = RatingExtensions.FromApiValue(dto.Rating),
        FavCount = dto.FavCount,
        Score = dto.Score.Total,
        Description = dto.Description,
        Tags = new PostTags
        {
            General = dto.Tags.General,
            Artist = dto.Tags.Artist,
            Character = dto.Tags.Character,
            Copyright = dto.Tags.Copyright,
            Species = dto.Tags.Species,
            Meta = dto.Tags.Meta,
            Lore = dto.Tags.Lore,
            Invalid = dto.Tags.Invalid
        }
    };
}

internal static class TagMapper
{
    public static Tag ToDomain(TagDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        PostCount = dto.PostCount,
        Category = (TagCategory)dto.Category
    };
}

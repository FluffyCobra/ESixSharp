using ESixSharp.Domain.Entities;
using ESixSharp.Domain.Enums;
using ESixSharp.Infrastructure.Http.Models;
using System.IO;

namespace ESixSharp.Infrastructure.Http.Mapping;

internal static class PostMapper
{
    public static Post ToDomain(PostDto dto) => new()
    {
        Id = dto.Id,
        CreatedAt = dto.CreatedAt,
        UpdatedAt = dto.UpdatedAt,
        ImageUrl = dto.Preview.Url ?? dto.Sample.Url ?? string.Empty,
        OriginalImageUrl = dto.File.Url ?? dto.Sample.Url ?? dto.Preview.Url ?? string.Empty,
        FileExtension = ResolveFileExtension(dto),
        MediaKind = ResolveMediaKind(dto),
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

    private static string ResolveFileExtension(PostDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.File.Ext))
        {
            return dto.File.Ext.Trim().TrimStart('.').ToLowerInvariant();
        }

        var sourceUrl = dto.File.Url ?? dto.Sample.Url ?? dto.Preview.Url;
        if (string.IsNullOrWhiteSpace(sourceUrl))
        {
            return string.Empty;
        }

        try
        {
            var uri = new Uri(sourceUrl, UriKind.Absolute);
            return Path.GetExtension(uri.AbsolutePath).TrimStart('.').ToLowerInvariant();
        }
        catch (UriFormatException)
        {
            return Path.GetExtension(sourceUrl).TrimStart('.').ToLowerInvariant();
        }
    }

    private static MediaKind ResolveMediaKind(PostDto dto)
    {
        return ResolveFileExtension(dto) switch
        {
            "jpg" or "jpeg" or "png" or "webp" => MediaKind.Image,
            "gif" => MediaKind.AnimatedImage,
            "webm" or "mp4" or "mov" => MediaKind.Video,
            _ => MediaKind.Unknown
        };
    }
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

internal static class CommentMapper
{
    public static PostComment ToDomain(CommentDto dto) => new()
    {
        Id = dto.Id,
        PostId = dto.PostId,
        Body = dto.Body,
        CreatorName = dto.CreatorName,
        CreatedAt = dto.CreatedAt,
        Score = dto.Score,
        IsHidden = dto.IsHidden
    };
}

internal static class WikiPageMapper
{
    public static WikiPage ToDomain(WikiPageDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        Body = dto.Body,
        CreatedAt = dto.CreatedAt,
        UpdatedAt = dto.UpdatedAt
    };
}

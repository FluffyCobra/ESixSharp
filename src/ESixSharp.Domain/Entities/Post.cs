using ESixSharp.Domain.Enums;

namespace ESixSharp.Domain.Entities;

public class Post
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string OriginalImageUrl { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public MediaKind MediaKind { get; set; }
    public PostTags Tags { get; set; } = new();
    public Rating Rating { get; set; }
    public int FavCount { get; set; }
    public int Score { get; set; }
    public string Description { get; set; } = string.Empty;
}

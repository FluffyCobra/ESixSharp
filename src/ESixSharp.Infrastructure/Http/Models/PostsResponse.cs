using System.Text.Json.Serialization;

namespace ESixSharp.Infrastructure.Http.Models;

public class PostsResponse
{
    [JsonPropertyName("posts")]
    public List<PostDto> Posts { get; set; } = [];
}

public class PostDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [JsonPropertyName("preview")]
    public PostImageDto Preview { get; set; } = new();

    [JsonPropertyName("sample")]
    public PostImageDto Sample { get; set; } = new();

    [JsonPropertyName("file")]
    public PostImageDto File { get; set; } = new();

    [JsonPropertyName("tags")]
    public PostTagsDto Tags { get; set; } = new();

    [JsonPropertyName("rating")]
    public string Rating { get; set; } = "s";

    [JsonPropertyName("fav_count")]
    public int FavCount { get; set; }

    [JsonPropertyName("score")]
    public ScoreDto Score { get; set; } = new();

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}

public class PostImageDto
{
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("ext")]
    public string? Ext { get; set; }
}

public class PostTagsDto
{
    [JsonPropertyName("general")]
    public List<string> General { get; set; } = [];

    [JsonPropertyName("artist")]
    public List<string> Artist { get; set; } = [];

    [JsonPropertyName("character")]
    public List<string> Character { get; set; } = [];

    [JsonPropertyName("copyright")]
    public List<string> Copyright { get; set; } = [];

    [JsonPropertyName("species")]
    public List<string> Species { get; set; } = [];

    [JsonPropertyName("meta")]
    public List<string> Meta { get; set; } = [];

    [JsonPropertyName("lore")]
    public List<string> Lore { get; set; } = [];

    [JsonPropertyName("invalid")]
    public List<string> Invalid { get; set; } = [];
}

public class ScoreDto
{
    [JsonPropertyName("up")]
    public int Up { get; set; }

    [JsonPropertyName("down")]
    public int Down { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }
}

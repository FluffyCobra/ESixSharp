using System.Text.Json.Serialization;

namespace ESixSharp.Infrastructure.Http.Models;

public class TagDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("post_count")]
    public int PostCount { get; set; }

    [JsonPropertyName("category")]
    public int Category { get; set; }
}

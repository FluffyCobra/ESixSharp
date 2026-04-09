namespace ESixSharp.Application.Configuration;

public class E621Options
{
    public const string SectionName = "E621";

    public string UserAgent { get; set; } = "ESixBot/1.0 (by user on e621)";
    public string? Username { get; set; }
    public string? ApiKey { get; set; }
    public string BaseUrl { get; set; } = "https://e621.net";
    public int MaxRequestsPerSecond { get; set; } = 1;
}

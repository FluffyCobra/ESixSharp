namespace ESixSharp.Domain.Entities;

public sealed class PostComment
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public string Body { get; set; } = string.Empty;
    public string CreatorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int Score { get; set; }
    public bool IsHidden { get; set; }
}
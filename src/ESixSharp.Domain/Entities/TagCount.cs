namespace ESixSharp.Domain.Entities;

public class TagCount
{
    public string TagName { get; set; } = string.Empty;
    public int Count { get; set; }
    public string? Category { get; set; }
}

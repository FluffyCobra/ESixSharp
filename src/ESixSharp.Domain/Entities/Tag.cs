using ESixSharp.Domain.Enums;

namespace ESixSharp.Domain.Entities;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int PostCount { get; set; }
    public TagCategory Category { get; set; }
}

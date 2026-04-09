namespace ESixSharp.Domain.Entities;

public class PostTags
{
    public List<string> General { get; set; } = [];
    public List<string> Artist { get; set; } = [];
    public List<string> Character { get; set; } = [];
    public List<string> Copyright { get; set; } = [];
    public List<string> Species { get; set; } = [];
    public List<string> Meta { get; set; } = [];
    public List<string> Lore { get; set; } = [];
    public List<string> Invalid { get; set; } = [];

    public IEnumerable<string> GetAllTags()
    {
        return General
            .Concat(Artist)
            .Concat(Character)
            .Concat(Copyright)
            .Concat(Species)
            .Concat(Meta)
            .Concat(Lore)
            .Concat(Invalid);
    }
}

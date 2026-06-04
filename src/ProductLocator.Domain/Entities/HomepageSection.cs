namespace ProductLocator.Domain.Entities;

public class HomepageSection : BaseEntity
{
    public string SectionKey { get; set; } = string.Empty; // hero, featured, categories, etc.
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public string? ContentJson { get; set; } // flexible JSON content
}

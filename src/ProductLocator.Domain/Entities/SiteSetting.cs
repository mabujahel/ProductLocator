namespace ProductLocator.Domain.Entities;

public class SiteSetting
{
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string? Group { get; set; } // appearance, seo, general
}

namespace ProductLocator.Domain.Entities;

public class ProductImage : BaseEntity
{
    public string Url { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string? AltAr { get; set; }
    public string? AltEn { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}

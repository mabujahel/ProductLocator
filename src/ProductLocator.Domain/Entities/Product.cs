using ProductLocator.Domain.Enums;

namespace ProductLocator.Domain.Entities;

public class Product : BaseEntity
{
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Code { get; set; }
    public string? BarCode { get; set; }
    public string? MainImageUrl { get; set; }
    public AvailabilityStatus Status { get; set; } = AvailabilityStatus.Available;
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public int ViewCount { get; set; }
    public int SearchCount { get; set; }

    // SEO
    public string? MetaTitleAr { get; set; }
    public string? MetaTitleEn { get; set; }
    public string? MetaDescriptionAr { get; set; }
    public string? MetaDescriptionEn { get; set; }
    public string? Slug { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int? BrandId { get; set; }
    public Brand? Brand { get; set; }

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<ProductLocation> ProductLocations { get; set; } = new List<ProductLocation>();
}

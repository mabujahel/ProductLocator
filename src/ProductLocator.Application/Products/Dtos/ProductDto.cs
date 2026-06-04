using ProductLocator.Domain.Enums;

namespace ProductLocator.Application.Products.Dtos;

public class ProductDto
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Code { get; set; }
    public string? MainImageUrl { get; set; }
    public AvailabilityStatus Status { get; set; }
    public bool IsFeatured { get; set; }
    public string? Slug { get; set; }
    public int CategoryId { get; set; }
    public string CategoryNameAr { get; set; } = string.Empty;
    public string CategoryNameEn { get; set; } = string.Empty;
    public int? BrandId { get; set; }
    public string? BrandNameAr { get; set; }
    public string? BrandNameEn { get; set; }
    public List<string> ImageUrls { get; set; } = [];
    public List<LocationDto> Locations { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class LocationDto
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? AddressAr { get; set; }
    public string? AddressEn { get; set; }
    public string? City { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Phone { get; set; }
    public string? WorkingHours { get; set; }
    public string? LocationType { get; set; }
    public AvailabilityStatus StockStatus { get; set; }
}

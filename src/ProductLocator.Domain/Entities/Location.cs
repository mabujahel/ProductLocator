namespace ProductLocator.Domain.Entities;

public class Location : BaseEntity
{
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? AddressAr { get; set; }
    public string? AddressEn { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Phone { get; set; }
    public string? WorkingHours { get; set; }
    public string? LocationType { get; set; } // Store, Distributor, Branch
    public bool IsActive { get; set; } = true;

    public ICollection<ProductLocation> ProductLocations { get; set; } = new List<ProductLocation>();
}

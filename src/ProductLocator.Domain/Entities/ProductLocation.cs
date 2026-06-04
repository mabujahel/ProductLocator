using ProductLocator.Domain.Enums;

namespace ProductLocator.Domain.Entities;

public class ProductLocation
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public AvailabilityStatus StockStatus { get; set; } = AvailabilityStatus.Available;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
}

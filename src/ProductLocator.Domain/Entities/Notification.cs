namespace ProductLocator.Domain.Entities;

public class Notification : BaseEntity
{
    public string? UserId { get; set; }
    public string Type { get; set; } = string.Empty; // ProductAdded, ProductUpdated, LocationAdded
    public string MessageAr { get; set; } = string.Empty;
    public string MessageEn { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public string? Link { get; set; }
}

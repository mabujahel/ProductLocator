namespace ProductLocator.Domain.Entities;

public class MediaFile : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? MimeType { get; set; }
    public long Size { get; set; }
    public string? UploadedBy { get; set; }
}

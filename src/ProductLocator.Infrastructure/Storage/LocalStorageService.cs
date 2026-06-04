using ProductLocator.Domain.Interfaces;

namespace ProductLocator.Infrastructure.Storage;

public class LocalStorageService : IStorageService
{
    private readonly string _uploadsPath;
    private readonly string _baseUrl;

    public LocalStorageService(string uploadsPath, string baseUrl)
    {
        _uploadsPath = uploadsPath;
        _baseUrl = baseUrl;
        Directory.CreateDirectory(_uploadsPath);
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
    {
        var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
        var filePath = Path.Combine(_uploadsPath, uniqueName);

        await using var stream = File.Create(filePath);
        await fileStream.CopyToAsync(stream);

        return $"{_baseUrl}/uploads/{uniqueName}";
    }

    public Task DeleteAsync(string fileUrl)
    {
        var fileName = Path.GetFileName(new Uri(fileUrl).LocalPath);
        var filePath = Path.Combine(_uploadsPath, fileName);
        if (File.Exists(filePath))
            File.Delete(filePath);
        return Task.CompletedTask;
    }
}

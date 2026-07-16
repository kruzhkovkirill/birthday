namespace Pozdravlyator.Services;

public class PhotoStorageService(IWebHostEnvironment environment, ILogger<PhotoStorageService> logger) : IPhotoStorageService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSize = 5 * 1024 * 1024;

    private string UploadsDirectory =>
        Path.Combine(environment.WebRootPath, "uploads", "photos");

    public bool IsValidPhoto(IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaxFileSize)
            return false;

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return AllowedExtensions.Contains(extension);
    }

    public async Task<string?> SavePhotoAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return null;

        if (!IsValidPhoto(file))
            throw new InvalidOperationException("Недопустимый формат или размер файла.");

        Directory.CreateDirectory(UploadsDirectory);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(UploadsDirectory, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"uploads/photos/{fileName}";
    }

    public void DeletePhoto(string? photoPath)
    {
        if (string.IsNullOrWhiteSpace(photoPath))
            return;

        var fullPath = Path.Combine(environment.WebRootPath, photoPath.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(fullPath))
            return;

        try
        {
            File.Delete(fullPath);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Не удалось удалить файл {PhotoPath}", photoPath);
        }
    }
}

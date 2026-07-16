namespace Pozdravlyator.Services;

public interface IPhotoStorageService
{
    Task<string?> SavePhotoAsync(IFormFile? file);
    void DeletePhoto(string? photoPath);
    bool IsValidPhoto(IFormFile file);
}

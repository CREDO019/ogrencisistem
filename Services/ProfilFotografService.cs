using Microsoft.AspNetCore.Http;

namespace OgrenciDersYonetim.Services;

public class ProfilFotografService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png"
    };

    private readonly IWebHostEnvironment _environment;

    public ProfilFotografService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<(bool Success, string? FilePath, string? ErrorMessage)> SaveAsync(
        IFormFile? file,
        string folderName,
        string? currentPath = null)
    {
        if (file is null || file.Length == 0)
        {
            return (true, currentPath, null);
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var contentType = file.ContentType.Trim().ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension) || !AllowedContentTypes.Contains(contentType))
        {
            return (false, null, "Sadece JPG, JPEG veya PNG dosyasi yukleyebilirsiniz.");
        }

        if (file.Length > 2 * 1024 * 1024)
        {
            return (false, null, "Dosya boyutu en fazla 2 MB olabilir.");
        }

        var webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var targetFolder = Path.Combine(webRootPath, "images", folderName);
        Directory.CreateDirectory(targetFolder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(targetFolder, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        DeleteManagedFile(currentPath);

        return (true, $"/images/{folderName}/{fileName}", null);
    }

    private void DeleteManagedFile(string? currentPath)
    {
        if (string.IsNullOrWhiteSpace(currentPath) || !currentPath.StartsWith("/images/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var relativePath = currentPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var fullPath = Path.Combine(webRootPath, relativePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}

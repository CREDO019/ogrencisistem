using Microsoft.AspNetCore.Http;

namespace OgrenciDersYonetim.Services;

public class HaftalikDersNotuDosyaService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf",
        ".doc",
        ".docx",
        ".ppt",
        ".pptx"
    };

    private readonly IWebHostEnvironment _environment;

    public HaftalikDersNotuDosyaService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<(bool Success, string? FilePath, string? FileName, string? ErrorMessage)> SaveAsync(
        IFormFile? file,
        string? currentPath = null)
    {
        if (file is null || file.Length == 0)
        {
            return (true, currentPath, null, null);
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return (false, null, null, "Sadece PDF, DOC, DOCX, PPT veya PPTX dosyasi yukleyebilirsiniz.");
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            return (false, null, null, "Dosya boyutu en fazla 10 MB olabilir.");
        }

        var webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var targetFolder = Path.Combine(webRootPath, "docs", "haftalik-ders-notlari");
        Directory.CreateDirectory(targetFolder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(targetFolder, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        DeleteManagedFile(currentPath);

        return (true, $"/docs/haftalik-ders-notlari/{fileName}", Path.GetFileName(file.FileName), null);
    }

    public void DeleteManagedFile(string? currentPath)
    {
        if (string.IsNullOrWhiteSpace(currentPath) || !currentPath.StartsWith("/docs/", StringComparison.OrdinalIgnoreCase))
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

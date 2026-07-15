using Microsoft.AspNetCore.Hosting;

namespace MedicalSupplies.Mvc.Services;

public class FileUploadService : IFileUploadService
{
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] AllowedExtensions =
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private const long MaxFileSize = 2 * 1024 * 1024;

    public FileUploadService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> UploadSupplyImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new Exception("Vui lòng chọn ảnh.");

        if (file.Length > MaxFileSize)
            throw new Exception("Ảnh không được vượt quá 2 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            throw new Exception("Chỉ cho phép file JPG, JPEG, PNG hoặc WEBP.");

        var uploadFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "supplies");

        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        var fileName = $"{Guid.NewGuid()}{extension}";

        var filePath = Path.Combine(uploadFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/supplies/{fileName}";
    }

    public void DeleteFile(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        var relativePath = path.TrimStart('/')
                               .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.Combine(
            _environment.WebRootPath,
            relativePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
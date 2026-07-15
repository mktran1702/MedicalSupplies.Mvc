using Microsoft.AspNetCore.Http;

namespace MedicalSupplies.Mvc.Services;

public interface IFileUploadService
{
    Task<string> UploadSupplyImageAsync(IFormFile file);

    void DeleteFile(string? path);
}

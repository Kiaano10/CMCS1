using Microsoft.AspNetCore.Http;
using CMCS1.Models;

namespace CMCS1.Services
{
    public interface IFileService
    {
        Task<ClaimFile> SaveAsync(IFormFile file, string webRootPath);
        bool IsAllowedExtension(string fileName);
        long MaxFileSize { get; }
    }
}

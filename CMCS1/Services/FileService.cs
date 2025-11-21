using CMCS1.Models;
using CMCS1.Services;
using Microsoft.AspNetCore.Http;

namespace CMCS1.Services
{
    public class FileService : IFileService
    {
        private readonly string[] _allowed = new[] { ".pdf", ".docx", ".xlsx" };
        public long MaxFileSize => 5 * 1024 * 1024; // 5MB

        public bool IsAllowedExtension(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            return _allowed.Contains(ext);
        }

        public async Task<ClaimFile> SaveAsync(IFormFile file, string webRootPath)
        {
            var uploads = Path.Combine(webRootPath ?? "wwwroot", "uploads");
            Directory.CreateDirectory(uploads);
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var stored = $"{Guid.NewGuid()}{ext}";
            var full = Path.Combine(uploads, stored);

            using (var fs = System.IO.File.Create(full))
            {
                await file.CopyToAsync(fs);
            }

            return new ClaimFile
            {
                OriginalFileName = file.FileName,
                StoredFileName = stored,
                Size = file.Length,
                ContentType = file.ContentType
            };
        }
    }
}

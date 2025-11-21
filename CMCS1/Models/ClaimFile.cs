using System.ComponentModel.DataAnnotations;

namespace CMCS1.Models
{
    public class ClaimFile
    {
        public int Id { get; set; }

        [Required] public string OriginalFileName { get; set; } = "";
        [Required] public string StoredFileName { get; set; } = "";
        [Required] public long Size { get; set; }
        [Required] public string ContentType { get; set; } = "";
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}

using System.ComponentModel.DataAnnotations;

namespace CMCS1.Models
{
    public class MonthlyClaimDocument
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public MonthlyClaim Claim { get; set; }


        [Required]
        public string FileName { get; set; }


        [Required]
        public string FilePath { get; set; }


        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS1.Models
{
    public enum ClaimStatus { Pending, Approved, Rejected }

    public class LecturerClaim
    {
        public int Id { get; set; }

        [Required] public string LecturerId { get; set; } = "";
        [Required][Display(Name = "Lecturer")] public string LecturerName { get; set; } = "";

        [Range(0.25, 1000, ErrorMessage = "Hours between 0.25 and 1000")] public decimal HoursWorked { get; set; }
        [Range(0.01, 10000, ErrorMessage = "Hourly rate must be positive")] public decimal HourlyRate { get; set; }

        [NotMapped]
        public decimal TotalAmount => Math.Round(HoursWorked * HourlyRate, 2);

        public string? Notes { get; set; }
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        // If autoapproved by system
        public bool AutoApprovedBySystem { get; set; } = false;

        // Link to file(s) - simple approach: one supporting file referenced in ClaimFile
        public int? ClaimFileId { get; set; }
        public ClaimFile? ClaimFile { get; set; }

        // Audit
        public string? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CMCS1.Models
{
    public class MonthlyClaim
    {
        public int Id { get; set; }


        [Required]
        public string LecturerId { get; set; }
        public ApplicationUser Lecturer { get; set; }


        [Range(1, 12)]
        public int Month { get; set; }


        [Range(2000, 2100)]
        public int Year { get; set; }


        [Range(0, 1000)]
        public decimal HoursWorked { get; set; }


        [Range(0, 10000)]
        public decimal HourlyRate { get; set; }


        [NotMapped]
        public decimal Amount => HoursWorked * HourlyRate;


        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;


        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;


        public string ApprovedById { get; set; }
        public ApplicationUser ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }


        public ICollection<MonthlyClaimDocument> Documents { get; set; } = new List<MonthlyClaimDocument>();
        public DateTime SubmissionDate { get; internal set; }
        public string Notes { get; set; }
    }
}

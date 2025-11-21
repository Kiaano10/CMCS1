using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CMCS1.ViewModels
{
    public class ClaimCreateViewModel
    {
        [Required] public string LecturerName { get; set; } = "";
        [Range(0.25, 1000)] public decimal HoursWorked { get; set; }
        [Range(0.01, 100000)] public decimal HourlyRate { get; set; }
        public string? Notes { get; set; }
        public IFormFile? SupportingDocument { get; set; }
    }
}

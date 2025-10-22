using System.ComponentModel.DataAnnotations;

namespace CMCS1.Models
{
    public class MonthlyClaimCreateViewModel
    {
        [Range(1, 12)]
        public int Month { get; set; }


        [Range(2000, 2100)]
        public int Year { get; set; }


        [Range(0.0, 1000.0)]
        public decimal HoursWorked { get; set; }


        [Range(0.0, 10000.0)]
        public decimal HourlyRate { get; set; }


        public IFormFile[] Documents { get; set; }
        public string LecturerId { get; internal set; }

        [MaxLength(500)]
        public string Notes { get; set; }

    }
}

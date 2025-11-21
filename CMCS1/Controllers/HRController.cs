using CMCS1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CMCS1.Controllers
{
    [Authorize(Roles = "HR")]
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HRController(ApplicationDbContext db) { _db = db; }

        // Exports approved claims as CSV
        public async Task<IActionResult> ExportApproved(DateTime? from, DateTime? to)
        {
            var q = _db.Claims.AsQueryable().Where(c => c.Status == CMCS1.Models.ClaimStatus.Approved);

            if (from.HasValue) q = q.Where(c => c.SubmittedAt >= from.Value);
            if (to.HasValue) q = q.Where(c => c.SubmittedAt <= to.Value);

            var list = await q.Include(c => c.ClaimFile).OrderBy(c => c.LecturerName).ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Id,Lecturer,Hours,Rate,Total,SubmittedAt,AutoApproved,FileName");
            foreach (var c in list)
            {
                var fileName = c.ClaimFile?.OriginalFileName?.Replace(",", " ") ?? "";
                sb.AppendLine($"{c.Id},{c.LecturerName},{c.HoursWorked},{c.HourlyRate},{c.TotalAmount},{c.SubmittedAt:o},{c.AutoApprovedBySystem},{fileName}");
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", $"ApprovedClaims_{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
        }

        public async Task<IActionResult> Index()
        {
            var approved = await _db.Claims.Where(c => c.Status == CMCS1.Models.ClaimStatus.Approved).ToListAsync();
            return View(approved);
        }
    }
}

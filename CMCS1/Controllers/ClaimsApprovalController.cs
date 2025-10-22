using CMCS1.Data;
using CMCS1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCS1.Controllers
{
    public class ClaimsApprovalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClaimsApprovalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /ClaimsApproval/Pending
        public async Task<IActionResult> Pending()
        {
            var pendingClaims = await _context.MonthlyClaims
                .Include(c => c.Documents)
                .Where(c => c.Status == ClaimStatus.Submitted || c.Status == ClaimStatus.Pending)
                .OrderByDescending(c => c.SubmittedAt)
                .ToListAsync();

            return View(pendingClaims);
        }

        // GET: /ClaimsApproval/Approved
        public async Task<IActionResult> Approved()
        {
            var approvedClaims = await _context.MonthlyClaims
                .Include(c => c.Documents)
                .Where(c => c.Status == ClaimStatus.Approved)
                .OrderByDescending(c => c.SubmittedAt)
                .ToListAsync();

            return View(approvedClaims);
        }

        // Approve a claim
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = await _context.MonthlyClaims.FindAsync(id);
            if (claim == null) return NotFound();

            claim.Status = ClaimStatus.Approved;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Pending));
        }

        // Reject a claim
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var claim = await _context.MonthlyClaims.FindAsync(id);
            if (claim == null) return NotFound();

            claim.Status = ClaimStatus.Rejected;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Pending));
        }
    }
}

using CMCS1.Data;

using CMCS1.Services;
using CMCS1.ViewModels;
using CMCS1.Models;
using CMCS1.Services;
using CMCS1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCS1.Controllers
{
    [Authorize]
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IAutomationService _automation;
        private readonly IFileService _fileService;
        private readonly IAuditService _audit;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public ClaimsController(ApplicationDbContext db, IAutomationService automation, IFileService fileService, IAuditService audit, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
        {
            _db = db; _automation = automation; _fileService = fileService; _audit = audit; _userManager = userManager; _env = env;
        }

        // Landing - role-based index
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Lecturer"))
            {
                var myClaims = await _db.Claims.Include(c => c.ClaimFile).Where(c => c.LecturerId == user.Id).OrderByDescending(c => c.SubmittedAt).ToListAsync();
                return View("IndexLecturer", myClaims);
            }
            else if (roles.Contains("Coordinator") || roles.Contains("Manager"))
            {
                var pending = await _db.Claims.Include(c => c.ClaimFile).OrderBy(c => c.Status).ThenByDescending(c => c.SubmittedAt).ToListAsync();
                return View("IndexApprover", pending);
            }
            else if (roles.Contains("HR"))
            {
                var approved = await _db.Claims.Include(c => c.ClaimFile).Where(c => c.Status == ClaimStatus.Approved).ToListAsync();
                return View("IndexHR", approved);
            }

            var all = await _db.Claims.Include(c => c.ClaimFile).ToListAsync();
            return View("IndexApprover", all);
        }

        [Authorize(Roles = "Lecturer")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var u = await _userManager.GetUserAsync(User);
            var vm = new ClaimCreateViewModel { LecturerName = u.UserName ?? u.Email ?? "Lecturer" };
            return View(vm);
        }

        [Authorize(Roles = "Lecturer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClaimCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            // file validation & save
            ClaimFile? savedFile = null;
            if (vm.SupportingDocument != null)
            {
                if (vm.SupportingDocument.Length > _fileService.MaxFileSize) { ModelState.AddModelError("", "File too large (max 5MB)."); return View(vm); }
                if (!_fileService.IsAllowedExtension(vm.SupportingDocument.FileName)) { ModelState.AddModelError("", "Invalid file type."); return View(vm); }

                try { savedFile = await _fileService.SaveAsync(vm.SupportingDocument, _env.WebRootPath); _db.ClaimFiles.Add(savedFile); await _db.SaveChangesAsync(); }
                catch (Exception ex) { ModelState.AddModelError("", "File save failed: " + ex.Message); return View(vm); }
            }

            var user = await _userManager.GetUserAsync(User);
            var claim = new LecturerClaim
            {
                LecturerId = user.Id,
                LecturerName = vm.LecturerName,
                HoursWorked = vm.HoursWorked,
                HourlyRate = vm.HourlyRate,
                Notes = vm.Notes,
                ClaimFileId = savedFile?.Id
            };

            // Automation evaluation
            var result = _automation.Evaluate(claim);
            if (result.Decision == AutomationDecision.AutoApprove)
            {
                claim.Status = ClaimStatus.Approved;
                claim.AutoApprovedBySystem = true;
                claim.ReviewedAt = DateTime.UtcNow;
                claim.ReviewedByUserId = "SYSTEM";
            }
            else
            {
                claim.Status = ClaimStatus.Pending;
                if (result.Decision == AutomationDecision.FlagForReview)
                    claim.Notes = (claim.Notes ?? "") + " | NeedsManualReview: " + result.Message;
            }

            _db.Claims.Add(claim);
            await _db.SaveChangesAsync();

            // Audit log
            await _audit.LogAsync(new AuditLog { ClaimId = claim.Id, Action = claim.AutoApprovedBySystem ? "AutoApproved" : "Submitted", PerformedByUserId = user.Id, Notes = result.Message });

            TempData["Success"] = claim.AutoApprovedBySystem ? "Claim auto-approved by system." : "Claim submitted successfully and pending review.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Coordinator,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = await _db.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            claim.Status = ClaimStatus.Approved;
            claim.ReviewedAt = DateTime.UtcNow;
            claim.ReviewedByUserId = user.Id;
            await _db.SaveChangesAsync();

            await _audit.LogAsync(new AuditLog { ClaimId = claim.Id, Action = "Approved", PerformedByUserId = user.Id });

            TempData["Success"] = $"Claim {id} approved.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Coordinator,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? reason)
        {
            var claim = await _db.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            claim.Status = ClaimStatus.Rejected;
            claim.ReviewedAt = DateTime.UtcNow;
            claim.ReviewedByUserId = user.Id;
            claim.Notes = (claim.Notes ?? "") + " | RejectionReason: " + (reason ?? "Not provided");
            await _db.SaveChangesAsync();

            await _audit.LogAsync(new AuditLog { ClaimId = claim.Id, Action = "Rejected", PerformedByUserId = user.Id, Notes = reason });

            TempData["Success"] = $"Claim {id} rejected.";
            return RedirectToAction(nameof(Index));
        }

        // Download supporting file
        [AllowAnonymous]
        public async Task<IActionResult> Download(int id)
        {
            var file = await _db.ClaimFiles.FindAsync(id);
            if (file == null) return NotFound();

            var path = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", file.StoredFileName);
            if (!System.IO.File.Exists(path)) return NotFound();

            return PhysicalFile(path, file.ContentType, file.OriginalFileName);
        }

        public async Task<IActionResult> Details(int id)
        {
            var claim = await _db.Claims.Include(c => c.ClaimFile).FirstOrDefaultAsync(c => c.Id == id);
            if (claim == null) return NotFound();
            return View(claim);
        }
    }
}

using CMCS1.Data;
using CMCS1.Models;
using Microsoft.AspNetCore.Mvc;


using Microsoft.EntityFrameworkCore;

namespace CMCS1.Controllers
{
    public class MonthlyClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MonthlyClaimsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /MonthlyClaims
        public async Task<IActionResult> Index()
        {
            // Simulate a current user (replace with real logic later)
            string currentUserId = "lecturer1";
            string currentUserRole = "Lecturer"; // Can be "Lecturer", "Coordinator", "Manager"

            if (currentUserRole == "Lecturer")
            {
                var myClaims = await _context.MonthlyClaims
                    .Include(c => c.Documents)
                    .Where(c => c.LecturerId == currentUserId)
                    .OrderByDescending(c => c.SubmittedAt)
                    .ToListAsync();

                return View("IndexMgmt", myClaims);
            }

            // Coordinators & Managers see all claims
            var allClaims = await _context.MonthlyClaims
                .Include(c => c.Documents)
                .OrderByDescending(c => c.SubmittedAt)
                .ToListAsync();

            return View("IndexMgmt", allClaims);
        }

        // GET: /MonthlyClaims/Create
        public IActionResult Create()
        {
            var model = new MonthlyClaimCreateViewModel
            {
                Month = DateTime.UtcNow.Month,
                Year = DateTime.UtcNow.Year
            };
            return View(model);
        }

        // POST: /MonthlyClaims/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MonthlyClaimCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Simulate current user
            string currentUserId = "lecturer1";

            var claim = new MonthlyClaim
            {
                LecturerId = currentUserId,
                Month = model.Month,
                Year = model.Year,
                HoursWorked = model.HoursWorked,
                HourlyRate = model.HourlyRate,
                Notes = model.Notes,
                Status = ClaimStatus.Submitted,
                SubmittedAt = DateTime.UtcNow
            };

            _context.MonthlyClaims.Add(claim);
            await _context.SaveChangesAsync(); // Save to get claim.Id

            // Handle file uploads
            if (model.Documents != null && model.Documents.Any())
            {
                var uploadRoot = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "claims", claim.Id.ToString());
                if (!Directory.Exists(uploadRoot))
                    Directory.CreateDirectory(uploadRoot);

                foreach (var file in model.Documents)
                {
                    if (file.Length <= 0) continue;

                    var ext = Path.GetExtension(file.FileName);
                    var safeName = $"{Guid.NewGuid()}{ext}";
                    var physicalPath = Path.Combine(uploadRoot, safeName);

                    using (var stream = System.IO.File.Create(physicalPath))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var doc = new MonthlyClaimDocument
                    {
                        ClaimId = claim.Id,
                        FileName = file.FileName,
                        FilePath = Path.Combine("uploads", "claims", claim.Id.ToString(), safeName).Replace("\\", "/")
                    };
                    _context.MonthlyClaimDocuments.Add(doc);
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /MonthlyClaims/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var claim = await _context.MonthlyClaims
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim == null)
                return NotFound();

            return View(claim);
        }
    }
}



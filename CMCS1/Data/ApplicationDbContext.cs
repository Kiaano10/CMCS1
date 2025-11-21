using CMCS1.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CMCS1.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opts) : base(opts) { }

        public DbSet<LecturerClaim> Claims { get; set; }
        public DbSet<ClaimFile> ClaimFiles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
    }
}


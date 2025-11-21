using CMCS1.Data;
using CMCS1.Models;
using CMCS1.Services;

namespace CMCS1.Services
{
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _db;
        public AuditService(ApplicationDbContext db) { _db = db; }

        public async Task LogAsync(AuditLog entry)
        {
            _db.AuditLogs.Add(entry);
            await _db.SaveChangesAsync();
        }
    }
}

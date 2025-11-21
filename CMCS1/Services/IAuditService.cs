using CMCS1.Models;

namespace CMCS1.Services
{
    public interface IAuditService
    {
        Task LogAsync(AuditLog entry);
    }
}

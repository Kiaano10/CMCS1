namespace CMCS1.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public string Action { get; set; } = ""; // e.g., "Submitted", "AutoApproved", "Approved", "Rejected"
        public string PerformedByUserId { get; set; } = "";
        public string? Notes { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}

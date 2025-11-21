using CMCS1.Models;

namespace CMCS1.Services
{
    public enum AutomationDecision { AutoApprove, FlagForReview, KeepPending }

    public class AutomationResult
    {
        public AutomationDecision Decision { get; set; }
        public string Message { get; set; } = "";
    }

    public interface IAutomationService
    {
        AutomationResult Evaluate(LecturerClaim claim);
    }
}

using CMCS1.Models;

namespace CMCS1.Services
{
    public class AutomationService : IAutomationService
    {
        // Thresholds (change for Part 3 enhancements)
        private const decimal MaxHoursForAutoApprove = 40m;
        private const decimal MaxRateForAutoApprove = 500m;

        public AutomationResult Evaluate(LecturerClaim claim)
        {
            if (claim.HoursWorked <= 0 || claim.HourlyRate <= 0)
                return new AutomationResult { Decision = AutomationDecision.FlagForReview, Message = "Invalid numeric values." };

            if (claim.HoursWorked <= MaxHoursForAutoApprove && claim.HourlyRate <= MaxRateForAutoApprove)
                return new AutomationResult { Decision = AutomationDecision.AutoApprove, Message = "Meets auto-approval rules." };

            if (claim.HoursWorked > MaxHoursForAutoApprove || claim.HourlyRate > MaxRateForAutoApprove)
                return new AutomationResult { Decision = AutomationDecision.FlagForReview, Message = "Exceeds auto-approval thresholds." };

            return new AutomationResult { Decision = AutomationDecision.KeepPending, Message = "Kept pending." };
        }
    }
}

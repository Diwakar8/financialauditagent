namespace FinancialAudit.Agents.Models
{
    public class FinancialRecord
    {
        public string TransactionId { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }
    }

    public class FinancialReport
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpense { get; set; }
        public List<string> Issues { get; set; } = new();
    }
    public class AuditReport
    {
        public List<FinancialRecord> Records { get; set; } = new();

        public bool ReviewPassed { get; set; }

        public bool Approved { get; set; }

        public List<string> Discrepancies { get; set; } = new();

        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
    public enum AuditStatus
    {
        Prepared,
        UnderReview,
        RejectedByReviewer,
        Approved,
        SentToHumanReview
    }
}
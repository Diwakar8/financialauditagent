namespace FinancialAudit.Agents.Agents;

using FinancialAudit.Agents.Models;

public class ReviewerAgent
{
    public AuditReport Execute(AuditReport report)
    {
        Console.WriteLine("[Reviewer] Reviewing report...");

        if (report.Records.Count == 0)
        {
            Console.WriteLine("[Reviewer] Report rejected — empty dataset");
            report.ReviewPassed = false;
            return report;
        }

        if (report.Discrepancies.Count > 0)
        {
            Console.WriteLine($"[Reviewer] Found {report.Discrepancies.Count} issues");
        }

        report.ReviewPassed = true;

        Console.WriteLine("[Reviewer] Review complete");

        return report;
    }
}
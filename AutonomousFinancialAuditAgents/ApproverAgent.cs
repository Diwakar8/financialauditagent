namespace FinancialAudit.Agents.Agents;

using FinancialAudit.Agents.Models;

public class ApproverAgent
{
    public AuditReport Execute(AuditReport report)
    {
        Console.WriteLine("[Approver] Validating report...");

        if (!report.ReviewPassed)
        {
            Console.WriteLine("[Approver] Review incomplete — sending back");
            return report;
        }

        if (report.Discrepancies.Count == 0)
        {
            report.Approved = true;
            Console.WriteLine("[Approver] Report Approved");
        }

        return report;
    }
}
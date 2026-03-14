namespace FinancialAudit.Agents.Agents;

using FinancialAudit.Agents.Models;

public class HumanReviewAgent
{
    public void Execute(AuditReport report)
    {
        Console.WriteLine("\n[HumanReviewAgent] Discrepancies detected:");

        foreach (var d in report.Discrepancies)
        {
            Console.WriteLine($" - {d}");
        }

        Console.WriteLine("\nApprove anyway? (y/n)");

        var input = Console.ReadLine();

        if (input?.ToLower() == "y")
        {
            report.Approved = true;
            Console.WriteLine("[HumanReviewAgent] Approved by human.");
        }
        else
        {
            Console.WriteLine("[HumanReviewAgent] Rejected.");
        }
    }
}
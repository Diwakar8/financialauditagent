namespace FinancialAudit.Agents.Workflow;

using FinancialAudit.Agents.Agents;
using FinancialAudit.Agents.Models;

public class AuditWorkflow
{
    private readonly PreparerAgent preparer = new();
    private readonly ReviewerAgent reviewer = new();
    private readonly ApproverAgent approver = new();
    private readonly HumanReviewAgent human = new();

    public async Task RunAsync(List<FinancialRecord> records)
    {
        var report = preparer.Execute(records);
        Thread.Sleep(1000);
        while (true)
        {
            report = reviewer.Execute(report);

            if (!report.ReviewPassed)
            {
                Console.WriteLine("[Workflow] Sending report back to Preparer\n");
                report = preparer.Execute(records);
                continue;
            }
            Thread.Sleep(1000);
            report = approver.Execute(report);

            if (report.Approved)
                break;
            Thread.Sleep(1000);
            if (report.Discrepancies.Count > 0)
            {
                human.Execute(report);

                if (report.Approved)
                    break;
            }

            Console.WriteLine("[Workflow] Re-review triggered\n");
        }

        await Task.CompletedTask;
    }
}
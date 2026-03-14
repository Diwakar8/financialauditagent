namespace FinancialAudit.Agents.Agents;

using FinancialAudit.Agents.Models;

public class PreparerAgent
{
    public AuditReport Execute(List<FinancialRecord> records)
    {
        Console.WriteLine("[Preparer] Preparing report...");

        var report = new AuditReport();

        Parallel.ForEach(records, record =>
        {
            lock (report)
            {
                report.Records.Add(record);

                if (record.Amount <= 0)
                {
                    report.Discrepancies.Add(
                        $"Invalid transaction amount: {record.TransactionId}"
                    );
                }
            }
        });

        Console.WriteLine($"[Preparer] Report generated with {report.Records.Count} records");

        return report;
    }
}
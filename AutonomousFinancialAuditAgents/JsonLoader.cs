using System.Text.Json;
using FinancialAudit.Agents.Models;

namespace FinancialAudit.Agents.Services;

public static class JsonLoader
{
    public static List<FinancialRecord> LoadRecords(string folder)
    {
        var records = new List<FinancialRecord>();

        foreach (var file in Directory.GetFiles(folder, "*.json"))
        {
            var json = File.ReadAllText(file);

            var record = JsonSerializer.Deserialize<FinancialRecord>(json);

            if (record != null)
                records.Add(record);
        }

        Console.WriteLine($"Loaded {records.Count} financial records");

        return records;
    }
}
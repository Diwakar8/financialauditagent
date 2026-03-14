using FinancialAudit.Agents.Agents;
using FinancialAudit.Agents.Services;
using FinancialAudit.Agents.Workflow;

Console.WriteLine("Autonomous Financial Audit Multi-Agent System\n");

// Get the current application's base directory
string appBasePath = AppDomain.CurrentDomain.BaseDirectory;

// Combine with a relative path to a 'Data' subfolder
string dataFolderPath = Path.Combine(appBasePath, "data");

var records = JsonLoader.LoadRecords(dataFolderPath);

var workflow = new AuditWorkflow();

await workflow.RunAsync(records);

Console.WriteLine("\nAudit Completed");
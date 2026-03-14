namespace FinancialAudit.Agents.Agents;

public class OrchestratorAgent
{
    public void Log(string message)
    {
        Console.WriteLine($"[Orchestrator] {message}");
    }
}
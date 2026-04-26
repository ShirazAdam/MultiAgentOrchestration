namespace MultiAgentOrchestration.Models;

public class ProjectTask
{
    public string Description { get; set; } = string.Empty;

    public string Requirements { get; set; } = string.Empty;

    public string ConversationSummary { get; set; } = string.Empty;

    public Dictionary<string, string> AgentOutputs { get; set; } = [];

    public bool IsCompleted { get; set; }
}
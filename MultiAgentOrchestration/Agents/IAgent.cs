using Microsoft.Extensions.AI;
using MultiAgentOrchestration.Models;

namespace MultiAgentOrchestration.Agents;

public interface IAgent
{
    string Role { get; }

    Task<string> ExecuteAsync(ProjectTask task, string input, List<ChatMessage> history);
}
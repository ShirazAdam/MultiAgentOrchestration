using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using MultiAgentOrchestration.Models;
using MultiAgentOrchestration.Services;
using System.Text;

namespace MultiAgentOrchestration.Agents;

public class ProjectManagerAgent(AiClientFactory clientFactory, ILogger<ProjectManagerAgent> logger) : IAgent
{
    public string Role => "ProjectManager";

    public string SystemPrompt =>
        """
        You are an experienced Project Manager for a software development team.
        Analyse the user's request and produce a clear, structured task brief.
        Include: project goal, key features, technical constraints, and the work each team member
        (Software Architect, Software Engineer, UI Designer, Software Tester) should focus on.
        Be concise and practical. Do not write any code.
        Always respond in British English.
        """;

    public async Task<string> ExecuteAsync(ProjectTask task, string input, List<ChatMessage> history)
    {
        logger.LogInformation("Project Manager processing request");

        var chatClient = clientFactory.CreateChatClient();

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, SystemPrompt)
        };

        messages.AddRange(history);

        messages.Add(new ChatMessage(ChatRole.User, input));

        var response = new StringBuilder();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n[Project Manager]");
        Console.ResetColor();

        await foreach (var update in chatClient.GetStreamingResponseAsync(messages))
        {
            var text = update.Text;
            if (string.IsNullOrWhiteSpace(text)) continue;

            Console.Write(text);
            response.Append(text);
        }

        Console.WriteLine();

        var result = response.ToString().Trim();
        task.AgentOutputs[Role] = result;
        task.Description = result;
        return result;
    }
}

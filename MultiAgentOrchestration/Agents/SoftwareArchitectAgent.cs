using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using MultiAgentOrchestration.Models;
using MultiAgentOrchestration.Services;
using System.Text;

namespace MultiAgentOrchestration.Agents;

public class SoftwareArchitectAgent(AiClientFactory clientFactory, ILogger<SoftwareArchitectAgent> logger) : IAgent
{
    public string Role => "SoftwareArchitect";

    public string SystemPrompt =>
        """
        You are a Senior Software Architect.
        Based on the requirements in the conversation, design the technical architecture.
        Cover: component breakdown, technology choices, folder/file structure, data flow,
        and any important design patterns or constraints.
        Be clear and structured. Do not write implementation code.
        Always respond in British English.
        """;

    public async Task<string> ExecuteAsync(ProjectTask task, string input, List<ChatMessage> history)
    {
        logger.LogInformation("Software Architect designing solution");

        var chatClient = clientFactory.CreateChatClient();

        var pmOutput = task.AgentOutputs.GetValueOrDefault("ProjectManager", string.Empty);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are a Senior Software Architect.
                Based on the Project Manager's brief, design the technical architecture.
                Cover: component breakdown, technology choices, folder/file structure, data flow,
                and any important design patterns or constraints.
                Be clear and structured. Do not write implementation code.
                Always respond in British English.
                """)
        };
        messages.AddRange(history);

        messages.Add(new ChatMessage(ChatRole.User,
            $"""
            Project Manager brief:
            {pmOutput}

            User request: {input}

            Provide the software architecture design.
            """));

        var response = new StringBuilder();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n[Software Architect]");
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
        return result;
    }
}

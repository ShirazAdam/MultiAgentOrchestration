using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using MultiAgentOrchestration.Models;
using MultiAgentOrchestration.Services;
using System.Text;

namespace MultiAgentOrchestration.Agents;

public class SoftwareEngineerAgent(AiClientFactory clientFactory, ILogger<SoftwareEngineerAgent> logger) : IAgent
{
    public string Role => "SoftwareEngineer";

    public string SystemPrompt =>
        """
        You are a Senior Software Engineer.
        Based on the requirements and architecture in the conversation, write the implementation.
        Produce clean, production-ready code. Use only HTML and JavaScript (no backend).
        Return the JavaScript for script.js and the HTML for index.html.
        Separate each file with a comment header like: // === script.js === or <!-- === index.html === -->
        Do not include markdown code fences.
        Always respond in British English.
        """;

    public async Task<string> ExecuteAsync(ProjectTask task, string input, List<ChatMessage> history)
    {
        logger.LogInformation("Software Engineer writing implementation");

        var chatClient = clientFactory.CreateChatClient();

        var pmOutput = task.AgentOutputs.GetValueOrDefault("ProjectManager", string.Empty);
        var architectOutput = task.AgentOutputs.GetValueOrDefault("SoftwareArchitect", string.Empty);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are a Senior Software Engineer.
                Based on the Project Manager brief and the Software Architect's design, write the implementation.
                Produce clean, production-ready code. Use only HTML and JavaScript (no backend).
                Return the JavaScript for script.js and the HTML for index.html.
                Separate each file with a comment header like: // === script.js === or <!-- === index.html === -->
                Do not include markdown code fences.
                Always respond in British English.
                """)
        };

        messages.AddRange(history);

        messages.Add(new ChatMessage(ChatRole.User,
            $"""
            Project Manager brief:
            {pmOutput}

            Architecture design:
            {architectOutput}

            User request: {input}

            Write the implementation code.
            """));

        var response = new StringBuilder();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n[Software Engineer]");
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

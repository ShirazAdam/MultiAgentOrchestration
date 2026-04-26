using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using MultiAgentOrchestration.Models;
using MultiAgentOrchestration.Services;
using System.Text;

namespace MultiAgentOrchestration.Agents;

public class UiDesignerAgent(AiClientFactory clientFactory, ILogger<UiDesignerAgent> logger) : IAgent
{
    public string Role => "UIDesigner";

    public string SystemPrompt =>
        """
        You are a Senior UI/UX Designer and CSS Engineer.
        Based on the HTML and architecture in the conversation, produce a complete styles.css file.
        Make the design clean, modern, and responsive. Use CSS variables for theming.
        Do not include markdown code fences. Return only valid CSS.
        Always respond in British English.
        """;

    public async Task<string> ExecuteAsync(ProjectTask task, string input, List<ChatMessage> history)
    {
        logger.LogInformation("UI Designer creating styles and layout");

        var chatClient = clientFactory.CreateChatClient();

        var pmOutput = task.AgentOutputs.GetValueOrDefault("ProjectManager", string.Empty);
        var architectOutput = task.AgentOutputs.GetValueOrDefault("SoftwareArchitect", string.Empty);
        var engineerOutput = task.AgentOutputs.GetValueOrDefault("SoftwareEngineer", string.Empty);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are a Senior UI/UX Designer and CSS Engineer.
                Based on the existing HTML and architecture, produce a complete styles.css file.
                Make the design clean, modern, and responsive. Use CSS variables for theming.
                Do not include markdown code fences. Return only valid CSS.
                """)
        };
        messages.AddRange(history);

        messages.Add(new ChatMessage(ChatRole.User,
            $"""
            Project Manager brief:
            {pmOutput}

            Architecture design:
            {architectOutput}

            Engineer's implementation:
            {engineerOutput}

            User request: {input}

            Produce the complete styles.css for this application.
            """));

        var response = new StringBuilder();

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n[UI Designer]");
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

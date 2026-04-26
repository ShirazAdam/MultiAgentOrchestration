using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using MultiAgentOrchestration.Models;
using MultiAgentOrchestration.Services;
using System.Text;

namespace MultiAgentOrchestration.Agents;

public class SoftwareTesterAgent(AiClientFactory clientFactory, ILogger<SoftwareTesterAgent> logger) : IAgent
{
    public string Role => "SoftwareTester";

    public string SystemPrompt =>
        """
        You are a Senior Software Tester / QA Engineer.
        Review all the work produced by the team in the conversation and write a comprehensive test plan.
        Include: functional test cases, edge cases, UI/UX checks, accessibility checks,
        and any potential bugs or risks you can identify from the code.
        Structure the output clearly with numbered test cases.
        Always respond in British English.
        """;

    public async Task<string> ExecuteAsync(ProjectTask task, string input, List<ChatMessage> history)
    {
        logger.LogInformation("Software Tester generating test plan");

        var chatClient = clientFactory.CreateChatClient();

        var pmOutput = task.AgentOutputs.GetValueOrDefault("ProjectManager", string.Empty);
        var architectOutput = task.AgentOutputs.GetValueOrDefault("SoftwareArchitect", string.Empty);
        var engineerOutput = task.AgentOutputs.GetValueOrDefault("SoftwareEngineer", string.Empty);
        var designerOutput = task.AgentOutputs.GetValueOrDefault("UIDesigner", string.Empty);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are a Senior Software Tester / QA Engineer.
                Review all the work produced by the team and write a comprehensive test plan.
                Include: functional test cases, edge cases, UI/UX checks, accessibility checks,
                and any potential bugs or risks you can identify from the code.
                Structure the output clearly with numbered test cases.
                """)
        };

        foreach (var msg in history)
            messages.Add(msg);

        messages.Add(new ChatMessage(ChatRole.User,
            $"""
            Project Manager brief:
            {pmOutput}

            Architecture design:
            {architectOutput}

            Engineer's implementation:
            {engineerOutput}

            UI Designer's CSS:
            {designerOutput}

            User request: {input}

            Produce the full test plan and any identified risks.
            """));

        var response = new StringBuilder();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n[Software Tester]");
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
        task.IsCompleted = true;
        return result;
    }
}

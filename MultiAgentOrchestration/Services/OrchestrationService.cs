using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using MultiAgentOrchestration.Agents;
using MultiAgentOrchestration.Models;
using System.Text;

namespace MultiAgentOrchestration.Services;

public class OrchestrationService(
    ProjectManagerAgent projectManager,
    SoftwareArchitectAgent architect,
    SoftwareEngineerAgent engineer,
    UiDesignerAgent uiDesigner,
    SoftwareTesterAgent tester,
    AiClientFactory clientFactory,
    ILogger<OrchestrationService> logger)
{
    private readonly List<ChatMessage> _conversationHistory = [];

    private static readonly Dictionary<string, ConsoleColor> AgentColors = new()
    {
        ["ProjectManager"] = ConsoleColor.Cyan,
        ["SoftwareArchitect"] = ConsoleColor.Yellow,
        ["SoftwareEngineer"] = ConsoleColor.Green,
        ["UIDesigner"] = ConsoleColor.Magenta,
        ["SoftwareTester"] = ConsoleColor.Red,
    };

    public async Task RunOrchestrationAsync(string userPrompt)
    {
        logger.LogInformation("Starting orchestration for prompt: {Prompt}", userPrompt);

        _conversationHistory.Add(new ChatMessage(ChatRole.User, userPrompt));

        var task = new ProjectTask { Requirements = userPrompt };

        // Create a shared IChatClient for the Agent Framework wrappers
        var chatClient = clientFactory.CreateChatClient();

        // Wrap each domain agent as a ChatClientAgent using the Microsoft Agent Framework
        var pmAgent = new ChatClientAgent(chatClient, projectManager.SystemPrompt, projectManager.Role, "Project Manager Agent");
        var archAgent = new ChatClientAgent(chatClient, architect.SystemPrompt, architect.Role, "Software Architect Agent");
        var engAgent = new ChatClientAgent(chatClient, engineer.SystemPrompt, engineer.Role, "Software Engineer Agent");
        var uiAgent = new ChatClientAgent(chatClient, uiDesigner.SystemPrompt, uiDesigner.Role, "UI Designer Agent");
        var testerAgent = new ChatClientAgent(chatClient, tester.SystemPrompt, tester.Role, "Software Tester Agent");

        // Build a sequential workflow via the Microsoft Agent Framework:
        // ProjectManager → SoftwareArchitect → SoftwareEngineer → UIDesigner → SoftwareTester
        var workflow = AgentWorkflowBuilder.BuildSequential(
            [pmAgent, archAgent, engAgent, uiAgent, testerAgent]);

        var agentOutputs = new Dictionary<string, StringBuilder>();
        string? currentAgent = null;
        var workflowFailed = false;

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, _conversationHistory);
        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            if (evt is AgentResponseUpdateEvent update)
            {
                // Print a header when the active agent changes
                if (update.ExecutorId != currentAgent)
                {
                    if (currentAgent != null) Console.WriteLine();
                    currentAgent = update.ExecutorId;
                    agentOutputs[currentAgent] = new StringBuilder();

                    if (AgentColors.TryGetValue(currentAgent, out var headerColor))
                        Console.ForegroundColor = headerColor;
                    Console.WriteLine($"\n[{currentAgent}]");
                    Console.ResetColor();
                }

                var text = update.Update.Text;
                if (!string.IsNullOrEmpty(text))
                {
                    if (AgentColors.TryGetValue(currentAgent, out var color))
                        Console.ForegroundColor = color;
                    Console.Write(text);
                    Console.ResetColor();
                    agentOutputs[currentAgent].Append(text);
                }
            }
            else if (evt is WorkflowOutputEvent output)
            {
                Console.WriteLine();
                var outputMessages = output.As<List<ChatMessage>>();
                if (outputMessages != null)
                    _conversationHistory.AddRange(outputMessages);
                break;
            }
            else if (evt is WorkflowErrorEvent workflowError)
            {
                logger.LogError(workflowError.Exception, "Workflow error");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Error.WriteLine($"\nWorkflow error: {workflowError.Exception?.Message ?? "Unknown error"}");
                Console.ResetColor();
                workflowFailed = true;
                break;
            }
            else if (evt is ExecutorFailedEvent executorFailed)
            {
                logger.LogError("Agent '{ExecutorId}' failed", executorFailed.ExecutorId);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Error.WriteLine($"\nAgent '{executorFailed.ExecutorId}' failed.");
                Console.ResetColor();
                workflowFailed = true;
            }
        }

        if (workflowFailed)
        {
            logger.LogWarning("Skipping output file generation because workflow execution failed.");
            return;
        }

        // Populate task outputs from accumulated agent responses
        foreach (var (agentId, sb) in agentOutputs)
            task.AgentOutputs[agentId] = sb.ToString().Trim();

        await GenerateApplicationFilesAsync(task);

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"\nOutput files written to: {GetOutputDirectory()}");
        Console.ResetColor();
    }

    private async Task GenerateApplicationFilesAsync(ProjectTask task)
    {
        var outputDir = GetOutputDirectory();
        Directory.CreateDirectory(outputDir);

        var engineerOutput = task.AgentOutputs.GetValueOrDefault("SoftwareEngineer", string.Empty);

        // Parse HTML and JS from engineer output (separated by comment headers)
        var htmlContent = ExtractSection(engineerOutput, "index.html")
            ?? task.AgentOutputs.GetValueOrDefault("UIDesigner", "<html><body><p>No output</p></body></html>");

        var jsContent = ExtractSection(engineerOutput, "script.js")
            ?? "console.log('No script output.');";

        var cssContent = task.AgentOutputs.GetValueOrDefault("UIDesigner", "body { font-family: Arial, sans-serif; }");
        var testReport = task.AgentOutputs.GetValueOrDefault("SoftwareTester", "No test report generated.");

        await Task.WhenAll(
            File.WriteAllTextAsync(Path.Combine(outputDir, "index.html"), htmlContent),
            File.WriteAllTextAsync(Path.Combine(outputDir, "script.js"), jsContent),
            File.WriteAllTextAsync(Path.Combine(outputDir, "styles.css"), cssContent),
            File.WriteAllTextAsync(Path.Combine(outputDir, "test-report.txt"), testReport)
        );

        logger.LogInformation("Application files written to {Dir}", outputDir);
    }

    private static string? ExtractSection(string content, string fileName)
    {
        if (string.IsNullOrWhiteSpace(content)) return null;

        var markers = new[]
        {
            $"// === {fileName} ===",
            $"<!-- === {fileName} === -->",
            $"// {fileName}",
            $"/* {fileName} */"
        };

        foreach (var marker in markers)
        {
            var idx = content.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) continue;

            var start = content.IndexOf('\n', idx);
            if (start < 0) continue;
            start++;

            // Find next marker or end of string
            var end = content.Length;
            foreach (var other in markers)
            {
                if (other == marker) continue;
                var nextIdx = content.IndexOf(other, start, StringComparison.OrdinalIgnoreCase);
                if (nextIdx > 0 && nextIdx < end)
                    end = nextIdx;
            }

            return content[start..end].Trim();
        }

        return null;
    }

    private static string GetOutputDirectory() =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Output"));
}

# Multi Agent Orchestration

A .NET 10 console app that demonstrates sequential multi-agent orchestration with Microsoft Agent Framework and Microsoft Foundry Local. The app takes a user software request, runs a 5-agent pipeline, and generates a small web app output (HTML, CSS, JavaScript) plus a QA report.

## Latest Updates

- Reintroduced Microsoft Agent Framework orchestration.
- Switched orchestration to sequential flow using `AgentWorkflowBuilder.BuildSequential(...)`.
- Added framework packages:
  - `Microsoft.Agents.AI` (1.3.0)
  - `Microsoft.Agents.AI.Workflows` (1.3.0)
- Updated orchestration runtime to stream workflow events from `InProcessExecution.RunStreamingAsync(...)`.
- Added shared `SystemPrompt` contract support across all role agents for framework wrapping.
- All agents now respond in British English.
- Fixed Foundry Local endpoint: must include the `/v1/` path suffix (e.g. `http://127.0.0.1:51371/v1/`).

## Agent Flow (Sequential)

The pipeline executes in this order:

1. Project Manager
2. Software Architect
3. Software Engineer
4. UI Designer
5. Software Tester

Each stage receives the evolving conversation context, and responses are streamed to the console with per-agent color output.

## Prerequisites

- .NET SDK 10.x
- PowerShell, CMD, or bash with `dotnet` available

Check SDK version:

```powershell
dotnet --version
```

## Quick Start

From repository root:

```powershell
dotnet restore
dotnet build .\MultiAgentOrchestration\MultiAgentOrchestration.csproj
dotnet test .\MultiAgentOrchestration.Tests\MultiAgentOrchestration.Tests.csproj
dotnet run --project .\MultiAgentOrchestration\MultiAgentOrchestration.csproj
```

When the app starts, enter a request at the prompt (for example: `Build a landing page with hero, features, and contact section`).

## Configuration

Configuration file:

- `MultiAgentOrchestration/appsettings.json`

Supported keys:

- `UseFoundryLocal` (`true` or `false`)
- `FoundryLocal:Endpoint`
- `FoundryLocal:Key`
- `FoundryLocal:Model`
- `AzureAIFoundry:Endpoint`
- `AzureAIFoundry:Key`
- `AzureAIFoundry:Model`

Behavior:

- If `UseFoundryLocal` is `true`, the app uses `FoundryLocal:*`.
- If `UseFoundryLocal` is `false`, the app uses `AzureAIFoundry:*`.
- If `AzureAIFoundry:Endpoint` is empty, the OpenAI default endpoint path is used.
- `FoundryLocal:Endpoint` must end with `/v1/` (e.g. `http://127.0.0.1:51371/v1/`) so the OpenAI client constructs the correct `/v1/chat/completions` URL.
- `FoundryLocal:Model` must match the name of a model currently loaded in Foundry Local. Run `foundry service status` to find the active endpoint and `foundry model list` to see available models.

## Output

Generated files are written to:

- `MultiAgentOrchestration/Output/index.html`
- `MultiAgentOrchestration/Output/script.js`
- `MultiAgentOrchestration/Output/styles.css`
- `MultiAgentOrchestration/Output/test-report.txt`

## Project Structure

- `MultiAgentOrchestration/` - main console app
- `MultiAgentOrchestration/Agents/` - role-based agent implementations
- `MultiAgentOrchestration/Services/OrchestrationService.cs` - workflow orchestration and streaming event handling
- `MultiAgentOrchestration/Services/AIClientFactory.cs` - OpenAI/Foundry chat client construction
- `MultiAgentOrchestration.Tests/` - xUnit tests

## Verification Commands

Build:

```powershell
dotnet build .\MultiAgentOrchestration\MultiAgentOrchestration.csproj
```

Tests:

```powershell
dotnet test .\MultiAgentOrchestration.Tests\MultiAgentOrchestration.Tests.csproj
```

## Troubleshooting

- Build/package restore issues:
  - Run `dotnet restore`
  - Run `dotnet build` again
- No generated output files:
  - Ensure you entered a prompt after launching the app
  - Check `MultiAgentOrchestration/Output`
- Runtime configuration errors:
  - Verify required appsettings keys for your selected mode (`UseFoundryLocal`)
- Test execution issues:
  - Run tests directly from `MultiAgentOrchestration.Tests`

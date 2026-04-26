using MultiAgentOrchestration.Models;

namespace MultiAgentOrchestration.Tests;

public class ProjectTaskTests
{
    [Fact]
    public void ProjectTask_Initialisation_ShouldSetDefaults()
    {
        // Arrange & Act
        var task = new ProjectTask();

        // Assert
        Assert.Equal(string.Empty, task.Description);
        Assert.Equal(string.Empty, task.Requirements);
        Assert.Equal(string.Empty, task.ConversationSummary);
        Assert.NotNull(task.AgentOutputs);
        Assert.Empty(task.AgentOutputs);
        Assert.False(task.IsCompleted);
    }

    [Fact]
    public void ProjectTask_SetProperties_ShouldWork()
    {
        // Arrange
        var task = new ProjectTask
        {
            Description = "Test Description",
            Requirements = "Test Requirements",
            ConversationSummary = "Prior context",
            IsCompleted = true
        };
        task.AgentOutputs["Test"] = "Output";

        // Assert
        Assert.Equal("Test Description", task.Description);
        Assert.Equal("Test Requirements", task.Requirements);
        Assert.Equal("Prior context", task.ConversationSummary);
        Assert.True(task.IsCompleted);
        Assert.Equal("Output", task.AgentOutputs["Test"]);
    }

    [Fact]
    public void ProjectTask_AgentOutputs_ShouldStoreAllRoles()
    {
        var task = new ProjectTask();
        var roles = new[] { "ProjectManager", "SoftwareArchitect", "SoftwareEngineer", "UIDesigner", "SoftwareTester" };

        foreach (var role in roles)
            task.AgentOutputs[role] = $"{role} output";

        Assert.Equal(5, task.AgentOutputs.Count);
        foreach (var role in roles)
            Assert.Equal($"{role} output", task.AgentOutputs[role]);
    }
}

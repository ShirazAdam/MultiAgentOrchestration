using Microsoft.Extensions.Logging.Abstractions;
using MultiAgentOrchestration.Agents;

namespace MultiAgentOrchestration.Tests;

public class AgentTests
{
    [Fact]
    public void ProjectManagerAgent_Role_ShouldBeProjectManager()
    {
        var agent = new ProjectManagerAgent(null!, NullLogger<ProjectManagerAgent>.Instance);
        Assert.Equal("ProjectManager", agent.Role);
    }

    [Fact]
    public void SoftwareArchitectAgent_Role_ShouldBeSoftwareArchitect()
    {
        var agent = new SoftwareArchitectAgent(null!, NullLogger<SoftwareArchitectAgent>.Instance);
        Assert.Equal("SoftwareArchitect", agent.Role);
    }

    [Fact]
    public void SoftwareEngineerAgent_Role_ShouldBeSoftwareEngineer()
    {
        var agent = new SoftwareEngineerAgent(null!, NullLogger<SoftwareEngineerAgent>.Instance);
        Assert.Equal("SoftwareEngineer", agent.Role);
    }

    [Fact]
    public void UIDesignerAgent_Role_ShouldBeUIDesigner()
    {
        var agent = new UiDesignerAgent(null!, NullLogger<UiDesignerAgent>.Instance);
        Assert.Equal("UIDesigner", agent.Role);
    }

    [Fact]
    public void SoftwareTesterAgent_Role_ShouldBeSoftwareTester()
    {
        var agent = new SoftwareTesterAgent(null!, NullLogger<SoftwareTesterAgent>.Instance);
        Assert.Equal("SoftwareTester", agent.Role);
    }
}

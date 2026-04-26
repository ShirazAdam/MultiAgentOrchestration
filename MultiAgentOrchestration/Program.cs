using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MultiAgentOrchestration.Agents;
using MultiAgentOrchestration.Services;

var host = CreateHostBuilder(args).Build();

using var scope = host.Services.CreateScope();
var orchestrationService = scope.ServiceProvider.GetRequiredService<OrchestrationService>();

Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("=================================================");
Console.WriteLine("  Multi-Agent Software Development Team");
Console.WriteLine("  Type your request and press Enter.");
Console.WriteLine("  Type 'exit' or 'quit' to stop.");
Console.WriteLine("=================================================");
Console.ResetColor();

while (true)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("\n> ");
    Console.ResetColor();

    var input = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
        input.Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Goodbye.");
        break;
    }

    try
    {
        await orchestrationService.RunOrchestrationAsync(input);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nError: {ex.Message}");
        Console.ResetColor();
    }
}

static IHostBuilder CreateHostBuilder(string[] args) =>
    Host.CreateDefaultBuilder(args)
        .ConfigureAppConfiguration((_, config) =>
        {
            config.AddJsonFile(
                Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
                optional: false,
                reloadOnChange: true);
        })
        .ConfigureServices((_, services) =>
        {
            services.AddSingleton<AiClientFactory>();
            services.AddSingleton<ProjectManagerAgent>();
            services.AddSingleton<SoftwareArchitectAgent>();
            services.AddSingleton<SoftwareEngineerAgent>();
            services.AddSingleton<UiDesignerAgent>();
            services.AddSingleton<SoftwareTesterAgent>();
            services.AddSingleton<OrchestrationService>();
        })
        .ConfigureLogging(logging =>
        {
            logging.AddConsole();
            logging.SetMinimumLevel(LogLevel.Warning);
        });


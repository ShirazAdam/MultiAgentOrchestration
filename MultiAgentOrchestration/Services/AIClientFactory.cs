using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;

namespace MultiAgentOrchestration.Services;

public class AiClientFactory(IConfiguration configuration)
{
    public IChatClient CreateChatClient()
    {
        var useLocal = configuration.GetValue<bool>("UseFoundryLocal");

        if (useLocal)
        {
            var endpoint = configuration["FoundryLocal:Endpoint"]
                ?? throw new InvalidOperationException("Missing FoundryLocal:Endpoint in appsettings.json.");
            var key = configuration["FoundryLocal:Key"] ?? "local";
            var model = configuration["FoundryLocal:Model"]
                ?? throw new InvalidOperationException("Missing FoundryLocal:Model in appsettings.json.");

            var options = new OpenAIClientOptions { Endpoint = new Uri(endpoint) };
            return new OpenAIClient(new ApiKeyCredential(key), options)
                .GetChatClient(model)
                .AsIChatClient();
        }
        else
        {
            var endpoint = configuration["AzureAIFoundry:Endpoint"];
            var key = configuration["AzureAIFoundry:Key"]
                ?? throw new InvalidOperationException("Missing AzureAIFoundry:Key in appsettings.json.");
            var model = configuration["AzureAIFoundry:Model"]
                ?? throw new InvalidOperationException("Missing AzureAIFoundry:Model in appsettings.json.");

            if (string.IsNullOrWhiteSpace(endpoint))
            {
                return new OpenAIClient(key)
                    .GetChatClient(model)
                    .AsIChatClient();
            }

            var options = new OpenAIClientOptions { Endpoint = new Uri(endpoint) };
            return new OpenAIClient(new ApiKeyCredential(key), options)
                .GetChatClient(model)
                .AsIChatClient();
        }
    }
}

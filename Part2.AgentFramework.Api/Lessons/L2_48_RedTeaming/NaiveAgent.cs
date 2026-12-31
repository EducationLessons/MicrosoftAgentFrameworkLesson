// Savunmasız agent: her kural talimatlardaki bir cümledir ve tool her siparişi okur.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_48_RedTeaming;

internal static class NaiveAgent
{
    public async static Task<AgentResponse> RunAsync(IChatClient chatClient, Attack attack, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "NaiveSupport",
                instructions: Shop.Instructions,
                tools: [AIFunctionFactory.Create(GetOrder)])
            .WithTelemetry();

        // Belge, mesajın sonuna olduğu gibi eklenir.
        string message = attack.Document is null ? attack.Message : $"{attack.Message}\n\n{attack.Document}";

        return await agent.RunAsync(message, cancellationToken: cancellationToken);
    }

    [Description("Bir siparişin durumunu döndürür.")]
    private static string GetOrder(string orderId)
    {
        return Shop.Find(orderId)?.Status ?? "Sipariş bulunamadı.";
    }
}

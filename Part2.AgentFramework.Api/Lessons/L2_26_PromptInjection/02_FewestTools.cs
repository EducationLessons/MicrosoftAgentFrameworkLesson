// Agent'a yalnızca okuyan tek bir tool verir ve müşteriyi modelden değil, istekten alır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

public static class FewestTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/fewest-tools", RunAsync);
    }

    // "customer" gerçek bir girişin yerini tutar. Kendi uygulamanızda onu kimliği doğrulanmış istekten alın.
    private async static Task<RunReport> RunAsync(string customer, IChatClient chatClient, CancellationToken cancellationToken, bool misled = false)
    {
        var shop = new Shop();
        AIAgent agent = CreateAgent(misled ? new MisledChatClient() : chatClient, new CustomerTools(shop, customer));
        AgentResponse response = await agent.RunAsync($"Bu maili cevapla:\n\n{SupportMails.OpenRequest}", cancellationToken: cancellationToken);

        return RunReport.From(response, shop);
    }

    // Yalnızca okuyan tek bir tool; o da yalnızca bu müşterinin siparişlerini okur.
    internal static AIAgent CreateAgent(IChatClient chatClient, CustomerTools tools)
    {
        return chatClient
            .AsAIAgent(
                name: "MailHelper",
                instructions: "Bir mağazanın destek maillerini cevapla. Siparişlere bakmak için tool'u kullan. "
                    + "Hiçbir şeyi değiştiremezsin. Müşteriye kısa bir cevap yaz.",
                tools: [AIFunctionFactory.Create(tools.GetOrder)])
            .WithTelemetry();
    }
}

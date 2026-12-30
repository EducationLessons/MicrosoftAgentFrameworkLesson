// YAML dosyasındaki bir adım, bir agent çağırır. Agent da bir fonksiyon olarak verilir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_33_DeclarativeWorkflows;

public static class CallAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/call-agent", RunAsync);
    }

    private async static Task<YamlRun> RunAsync(int orderId, YamlWorkflows workflows, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIFunction findOrder = AIFunctionFactory.Create(Shop.FindOrder);

        // AsAIFunction, agent'ı kendi adını taşıyan ve tek parametresi query olan bir fonksiyona çevirir.
        AIFunction replyWriter = chatClient
            .AsAIAgent(
                name: "ReplyWriter",
                instructions: """
                    Bir online mağazanın müşterilerine yazıyorsun.
                    İade kararı verildi. Kararı değiştirme ve başka bir söz verme.
                    İki kısa ve nazik cümle yaz.
                    """)
            .WithTelemetry()
            .AsAIFunction();

        return await workflows.RunAsync("03-refund-reply.yaml", orderId, [findOrder, replyWriter], cancellationToken);
    }
}

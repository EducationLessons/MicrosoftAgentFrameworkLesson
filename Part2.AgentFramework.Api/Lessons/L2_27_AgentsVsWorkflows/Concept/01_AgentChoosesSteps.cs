// Agent yaklaşımı: iki tool'u ne zaman ve hangi sırayla kullanacağına model karar verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows.Concept;

public static class AgentChoosesSteps
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/agent-chooses-steps", ReplyAsync);
    }

    private async static Task<IResult> ReplyAsync(int orderId, string? message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("'message' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Adımları model seçer. Kodunuz yalnızca hedefi ve tool'ları verir.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "RefundAgent",
                instructions: """
                    Bir online mağazada iade taleplerini cevaplıyorsun.
                    Siparişe ve iade kuralına bak, asla tahmin etme.
                    Müşteriye iki kısa cümleyle cevap ver.
                    """,
                tools: [AIFunctionFactory.Create(Shop.FindOrder), AIFunctionFactory.Create(Shop.CheckRefund)])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(
            $"Sipariş: {orderId}\nMüşterinin mesajı: {message}", cancellationToken: cancellationToken);

        // Hangi adımların atıldığını ancak çalıştırmadan sonra öğrenirsiniz.
        IEnumerable<string> steps = response.Messages
            .SelectMany(item => item.Contents)
            .OfType<FunctionCallContent>()
            .Select(call => $"{call.Name}({string.Join(", ", call.Arguments?.Values ?? [])})");

        return Results.Ok(RunReport.From(response, [.. steps, "Cevabı yaz"]));
    }
}

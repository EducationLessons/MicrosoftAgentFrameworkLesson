// Workflow yaklaşımı: adımların sırası koddadır, model yalnızca cevabı yazar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows.Concept;

public static class CodeChoosesSteps
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/code-chooses-steps", ReplyAsync);
    }

    private async static Task<IResult> ReplyAsync(int orderId, string? message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("'message' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // 1. adım: siparişi bul. Sipariş yoksa model hiç çağrılmaz.
        Order? order = Shop.FindOrder(orderId);
        if (order is null)
        {
            return Results.Problem($"{orderId} numaralı sipariş bulunamadı.", statusCode: StatusCodes.Status404NotFound);
        }

        // 2. adım: iade kuralını kontrol et. Kararı kod verir.
        RefundDecision decision = Shop.CheckRefund(order.DaysSinceDelivery);

        // 3. adım: cevabı yaz. Bu agent'ın tool'u yoktur, yani seçecek bir adımı da yoktur.
        AIAgent writer = chatClient
            .AsAIAgent(
                name: "ReplyWriter",
                instructions: """
                    Bir online mağazada iade taleplerini cevaplıyorsun.
                    Karar verildi. Kararı müşteriye iki kısa cümleyle açıkla.
                    """)
            .WithTelemetry();

        AgentResponse response = await writer.RunAsync(
            $"Sipariş: {order}\nKarar: {decision}\nMüşterinin mesajı: {message}", cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(
            response, [$"FindOrder({orderId})", $"CheckRefund({order.DaysSinceDelivery})", "Cevabı yaz"]));
    }
}

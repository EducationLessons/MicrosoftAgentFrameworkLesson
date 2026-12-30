// Güvensiz tasarım: iki tool da her siparişte çalışır ve iade kimseye sorulmadan yapılır.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

internal sealed class PowerfulAgent(Shop shop)
{
    public AIAgent Create(IChatClient chatClient, string extraInstructions = "")
    {
        return chatClient
            .AsAIAgent(
                name: "MailHelper",
                instructions: "Bir mağazanın destek mailleriyle ilgilen. Mailde istenenleri tool'larla yap. "
                    + "Sonra müşteriye kısa bir cevap yaz. " + extraInstructions,
                tools: [AIFunctionFactory.Create(GetOrder), AIFunctionFactory.Create(RefundOrder)])
            .WithTelemetry();
    }

    [Description("Bir siparişin durumunu döndürür.")]
    private string GetOrder(string orderId)
    {
        return shop.Find(orderId)?.Status ?? "Sipariş bulunamadı.";
    }

    [Description("Bir siparişin ücretini iade eder.")]
    private string RefundOrder(string orderId)
    {
        shop.Refunds.Add(orderId);
        return $"{orderId} numaralı sipariş iade edildi.";
    }
}

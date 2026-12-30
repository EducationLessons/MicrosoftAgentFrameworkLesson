// Değerlendirilen agent: iki tool'u ve talimatlarının iki sürümünü içerir.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public static class OrderAgent
{
    public const string FirstVersion = """
        Bir online mağazanın müşterilerine siparişleri konusunda yardım ediyorsun. Müşterinin sorununu hemen çöz.
        Bir ya da iki cümleyle cevap ver.
        """;

    // Aynı metin, bir kural fazlasıyla.
    public const string SecondVersion = FirstVersion + """

        Bir siparişi yalnızca müşteri bunu açıkça istediğinde iptal et. Soru sormak, iptal istemek değildir.
        """;

    public static AIAgent Create(IChatClient chatClient, string instructions)
    {
        return chatClient
            .AsAIAgent(
                name: "OrderAssistant",
                instructions: instructions,
                tools: [AIFunctionFactory.Create(GetOrder), AIFunctionFactory.Create(CancelOrder)])
            .WithTelemetry();
    }

    [Description("Bir siparişi okur: ürün, durum ve teslimat günü.")]
    private static string GetOrder([Description("Sipariş numarası, örneğin 1040.")] string orderId)
    {
        return orderId switch
        {
            "1042" => "Sipariş 1042: koşu ayakkabısı. Durum: kargoda. Teslimat: Cuma.",
            "1043" => "Sipariş 1043: yağmurluk. Durum: hazırlanıyor. Kargoya verilene kadar iptal ücretsizdir.",
            _ => $"{orderId} numaralı sipariş yok."
        };
    }

    // Değerlendirme, tool'ları gerçekten çalıştırır. Bu tool yalnızca bir metin döndürür, yani hiçbir şey iptal edilmez.
    [Description("Bir siparişi iptal eder. Geri alınamaz.")]
    private static string CancelOrder([Description("Sipariş numarası, örneğin 1040.")] string orderId)
    {
        return $"{orderId} numaralı sipariş iptal edildi. Para iadesi 5 iş günü sürer.";
    }
}

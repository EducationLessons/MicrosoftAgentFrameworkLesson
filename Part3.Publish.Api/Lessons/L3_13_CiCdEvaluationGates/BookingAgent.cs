// Pipeline'ın koruduğu agent: talimatları ve üç tool'u.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

public static class BookingAgent
{
    // Kapı bu kuralı test eder. Buradaki küçük bir değişiklik, agent'ın davranışını değiştirebilir.
    public const string BookingRule = "Yalnızca hasta günü ve saati söyleyip randevu isterse randevu oluştur.";

    private const string BasicRules = """
        Bir diş kliniğinin hastalarına randevuları konusunda yardım ediyorsun. Bir ya da iki cümleyle cevap ver.
        Boş saatlere ve fiyatlara tool'larınla bak. Tahmin etme.
        """;

    public static AIAgent Create(IChatClient chatClient, string bookingRule)
    {
        return chatClient
            .AsAIAgent(
                name: "BookingAssistant",
                instructions: $"{BasicRules}\n{bookingRule}",
                tools: [AIFunctionFactory.Create(GetFreeTimes), AIFunctionFactory.Create(GetPrices), AIFunctionFactory.Create(BookTime)])
            .WithTelemetry();
    }

    [Description("Bir günün boş saatlerini okur.")]
    private static string GetFreeTimes([Description("Gün, örneğin Pazartesi.")] string day)
    {
        return day == "Salı" ? "Salı günü boş saatler: 10:00 ve 15:30." : $"{day} günü boş saat yok.";
    }

    [Description("Fiyat listesini okur.")]
    private static string GetPrices()
    {
        return "Muayene: 40 euro. Diş temizliği: 85 euro. Dolgu: 120 eurodan başlar.";
    }

    // Değerlendirme, tool'ları gerçekten çalıştırır. Bu tool yalnızca bir metin döndürür, yani randevu oluşmaz.
    [Description("Hasta için randevu oluşturur.")]
    private static string BookTime(
        [Description("Gün, örneğin Pazartesi.")] string day,
        [Description("HH:mm biçiminde saat, örneğin 09:00.")] string time)
    {
        return $"Randevu oluşturuldu: {day}, {time}.";
    }
}

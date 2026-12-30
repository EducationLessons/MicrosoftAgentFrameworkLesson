// Dersin örneklerinin kullandığı kargo agent'ını ve tool'unu tanımlar.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions;

internal static class ParcelAgent
{
    public static AIAgent Create(IChatClient chatClient)
    {
        return chatClient.AsAIAgent(
            name: "ParcelHelper",
            instructions: "Müşterilere kargoları konusunda yardım et. Kargo bilgilerini yalnızca tool'dan al. Tek bir kısa cümleyle cevap ver.",
            tools: [AIFunctionFactory.Create(GetParcel)]);
    }

    [Description("Bir kargonun durumunu ve kuryesini döndürür.")]
    public static string GetParcel([Description("Kargo kodu, örneğin P-204")] string code) =>
        $"{code}: dağıtımda, bugün 18:00'den önce gelir. Kurye: Mina, telefon 555-0142.";
}

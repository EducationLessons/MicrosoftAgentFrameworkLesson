// Dersin örneklerinin kullandığı sinema agent'ını ve tool'unu tanımlar.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware;

internal static class CinemaAgent
{
    public static AIAgent Create(IChatClient chatClient)
    {
        return chatClient.AsAIAgent(
            name: "CinemaHelper",
            instructions: "Sinema ziyaretçilerine yardım et. Seans saatlerini yalnızca tool'dan al. Tek bir kısa cümleyle cevap ver.",
            tools: [AIFunctionFactory.Create(GetShowTimes)]);
    }

    [Description("Bir filmin bugünkü seans saatlerini döndürür; film gösterimde değilse boş liste döndürür.")]
    public static string[] GetShowTimes([Description("Film adı")] string film) => film switch
    {
        "Gece Treni" => ["18:30", "21:00"],
        "Deniz Feneri" => ["20:15"],
        _ => []
    };
}

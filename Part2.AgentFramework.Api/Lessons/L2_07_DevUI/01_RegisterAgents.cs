// Agent'ları adlarıyla servis container'ına kaydeder, böylece DevUI onları bulabilir.

using System.ComponentModel;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_07_DevUI;

public static class RegisterAgents
{
    private const string TaskOrganizer = "TaskOrganizer";
    public const string DayPlanner = "DayPlanner";

    public static void AddAgents(WebApplicationBuilder builder)
    {
        // DevUI agent'ları servis container'ında bulur, bu yüzden onları orada adlarıyla kaydedin.
        builder.AddAIAgent(TaskOrganizer, (services, name) => services
            .GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: name,
                description: "Bir görevi adımlara böler.",
                instructions: "Kullanıcının görevini en fazla beş kısa, numaralı adıma böl. Yalnızca adımları döndür.")
            .WithTelemetry());

        builder.AddAIAgent(DayPlanner, (services, name) => services
            .GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: name,
                description: "Görev listesinden bir gün planlar.",
                instructions: "Kullanıcının görevlerine bak ve gün için kısa bir plan öner. Yalnızca listedeki görevleri kullan.",
                tools: [AIFunctionFactory.Create(GetTasks)])
            .WithTelemetry());
    }

    [Description("Kullanıcının haftanın bir günündeki görevlerini getirir.")]
    private static string[] GetTasks(DayOfWeek day)
    {
        return day == DayOfWeek.Monday
            ? ["Faturayı gönder (15 dakika)", "Demoyu hazırla (2 saat)", "Dişçiyi ara (5 dakika)"]
            : [];
    }
}

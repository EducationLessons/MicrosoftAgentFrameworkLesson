// Bir skill'i dosya olmadan, C# kodunda tanımlar; içeriği okunduğu anda hesaplanır.

using System.Globalization;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_14_AgentSkills;

public static class CodeSkill
{
    private readonly static string[] Team = ["Ayşe", "Mehmet", "Zeynep"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/code-skill", RunAsync);
    }

    private async static Task<SkillRun> RunAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AgentInlineSkill supportDuty = new AgentInlineSkill(
                name: "support-duty",
                description: "Bugün teknik destekte kimin nöbetçi olduğunu bilir. Bilgisayar, yazıcı ve ağ sorunlarında kullan.",
                instructions: "`duty-today` kaynağını oku. Kullanıcıya bugün kime yazacağını tek cümleyle söyle.")
            .AddResource("duty-today", GetDutyToday);

        using var skills = new AgentSkillsProvider(
            [supportDuty],
            new AgentSkillsProviderOptions { DisableLoadSkillApproval = true, DisableReadSkillResourceApproval = true });

        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "OfficeAssistant",
                ChatOptions = new ChatOptions { Instructions = "Ofis işlerinde yardım et. Kısa cevap ver." },
                AIContextProviders = [skills]
            })
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
        return SkillRun.From(response);
    }

    // Model kaynağı her okuduğunda çalışır. Gerçek bir uygulama burada veritabanına bakabilir.
    private static string GetDutyToday()
    {
        DateTime today = DateTime.UtcNow;
        return string.Create(CultureInfo.InvariantCulture, $"{today:yyyy-MM-dd}: {Team[today.DayOfYear % Team.Length]}");
    }
}

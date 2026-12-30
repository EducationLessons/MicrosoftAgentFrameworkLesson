// Skill'in yanındaki bir dosyayı gösterir; model onu yalnızca gerektiğinde okur.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_14_AgentSkills;

public static class ReferenceFile
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/reference-file", RunAsync);
    }

    private async static Task<SkillRun> RunAsync(
        string question, IChatClient chatClient, IWebHostEnvironment environment, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        using var skills = new AgentSkillsProvider(
            Path.Combine(environment.ContentRootPath, "Lessons", "L2_14_AgentSkills", "Skills"),
            // Model yalnızca "references" klasöründeki dosyaları okuyabilir. Skill klasöründen hiçbir script sunulmaz.
            fileOptions: new AgentFileSkillsSourceOptions
            {
                ResourceFilter = file => file.RelativeFilePath.StartsWith("references/", StringComparison.Ordinal),
                ScriptFilter = _ => false
            },
            options: new AgentSkillsProviderOptions { DisableLoadSkillApproval = true, DisableReadSkillResourceApproval = true },
            loggerFactory: loggerFactory);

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
}

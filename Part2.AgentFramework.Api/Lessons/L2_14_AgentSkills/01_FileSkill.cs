// Agent'a bir skill klasörü verir; model yalnızca göreve uyan skill'i yükler.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_14_AgentSkills;

public static class FileSkill
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/file-skill", RunAsync);
    }

    private async static Task<IResult> RunAsync(
        string? task, IChatClient chatClient, IWebHostEnvironment environment, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("'task' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Bu klasörde SKILL.md içeren her alt klasör bir skill'dir. Logger, atlanan skill'leri bildirir.
        using var skills = new AgentSkillsProvider(
            Path.Combine(environment.ContentRootPath, "Lessons", "L2_14_AgentSkills", "Skills"),
            // Bu dosyaları biz yazdık, bu yüzden yüklemek için onay gerekmez.
            options: new AgentSkillsProviderOptions { DisableLoadSkillApproval = true },
            loggerFactory: loggerFactory);

        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "OfficeAssistant",
                ChatOptions = new ChatOptions { Instructions = "Ofis işlerinde yardım et. Kısa cevap ver." },
                AIContextProviders = [skills]
            })
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(task, cancellationToken: cancellationToken);
        return Results.Ok(SkillRun.From(response));
    }
}

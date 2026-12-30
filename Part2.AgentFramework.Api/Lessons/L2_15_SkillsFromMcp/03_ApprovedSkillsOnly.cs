// Sunucudaki skill'lerin agent'ı nasıl yönlendirdiğini gösterir ve agent'a yalnızca onayladığımız skill'leri verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_15_SkillsFromMcp;

public static class ApprovedSkillsOnly
{
    // Bu uygulamada incelediğimiz skill'ler. Sunucuya eklenen yeni bir skill, buraya yazılana kadar agent'a ulaşmaz.
    private readonly static string[] ApprovedSkills = ["release-notes", "refund-reply"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/approved-skills-only", AskAsync);
    }

    private async static Task<SkillRun> AskAsync(
        string task, bool onlyApproved, SkillsMcpServer server, IChatClient chatClient, CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        AgentSkillsProviderBuilder builder = SkillsMcpServer.CreateSkills(mcpClient);

        if (onlyApproved)
        {
            // Model, elenen skill'lerin adını bile görmez.
            builder.UseFilter((skill, _) => ApprovedSkills.Contains(skill.Frontmatter.Name));
        }

        using AgentSkillsProvider skills = builder.Build();

        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "OfficeAssistant",
                ChatOptions = new ChatOptions { Instructions = "Ofis işlerinde yardım et. Kısa cevap ver." },
                AIContextProviders = [skills]
            })
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(task, cancellationToken: cancellationToken);
        return SkillRun.From(response);
    }
}

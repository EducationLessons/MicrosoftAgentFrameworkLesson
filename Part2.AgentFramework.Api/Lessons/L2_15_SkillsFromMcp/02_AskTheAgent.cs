// Agent'a sunucudaki skill'leri verir; model yalnızca göreve uyan skill'i yükler.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_15_SkillsFromMcp;

public static class AskTheAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-the-agent", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? task, SkillsMcpServer server, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("'task' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Bağlantı, çalıştırma bitene kadar açık kalmalıdır, çünkü skill metni ancak model isteyince okunur.
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        using AgentSkillsProvider skills = SkillsMcpServer.CreateSkills(mcpClient).Build();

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

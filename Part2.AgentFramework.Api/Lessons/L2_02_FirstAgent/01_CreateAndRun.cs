// Bir chat client'tan ilk agent'ı oluşturur ve tek bir görevle çalıştırır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_02_FirstAgent;

public static class CreateAndRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/create-and-run", RunAsync);
    }

    private async static Task<IResult> RunAsync(string? task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("'task' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Agent, chat client'ın etrafındaki bir nesnedir. Onu oluşturmak modeli çağırmaz.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "Kullanıcının görevini en fazla beş kısa, numaralı adıma böl. Yalnızca adımları döndür.")
            .WithTelemetry();

        // Modeli bu çağırır. Agent, kullanıcının görevine kendi talimatlarını ekler.
        AgentResponse response = await agent.RunAsync(task, cancellationToken: cancellationToken);

        return Results.Ok(new CreateAndRunResponse(response.Text));
    }
}

public record CreateAndRunResponse(string Answer);

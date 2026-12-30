// Bir agent'ı AsAIFunction ile tool'a çevirir ve başka bir agent'a verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_13_AgentAsTool;

public static class AgentToTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/agent-to-tool", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Uzman: kendi talimatları ve kendi tool'u olan normal bir agent.
        AIAgent roomAgent = Specialists.CreateRoomAgent(chatClient);

        // Ana agent uzmanı bir tool olarak alır. FindFreeRooms'u hiç görmez.
        AIAgent officeAssistant = chatClient
            .AsAIAgent(
                name: "OfficeAssistant",
                instructions: "Toplantı planlamaya yardım et. Yalnızca tool'ların döndürdüğü bilgileri kullan. Kısa cevap ver.",
                tools: [roomAgent.AsAIFunction()])
            .WithTelemetry();

        AgentResponse response = await officeAssistant.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(RunResult.From(response));
    }
}

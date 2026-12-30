// Compaction olmadan her turda bütün geçmişin gönderildiğini ve input token'ların büyüdüğünü gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_20_Compaction;

public static class WithoutCompaction
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/without-compaction", RunAsync);
    }

    private async static Task<IResult> RunAsync(string? lastQuestion, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(lastQuestion))
        {
            return Results.Problem("'lastQuestion' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        var recorder = new RecordingChatClient(chatClient);

        // Normal bir agent. Session bütün mesajları tutar ve agent her turda hepsini gönderir.
        AIAgent agent = recorder
            .AsAIAgent(TripConversation.Instructions, name: "TripPlanner")
            .WithTelemetry();

        return Results.Ok(await TripConversation.RunAsync(agent, recorder, lastQuestion, cancellationToken));
    }
}

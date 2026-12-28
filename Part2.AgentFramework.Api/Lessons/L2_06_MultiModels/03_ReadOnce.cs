using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_06_MultiModels;

public static class ReadOnce
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-once", ReadThenAskAsync);
    }

    private static async Task<IResult> ReadThenAskAsync(
        string question, string followUp, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("Send a PNG or JPEG image.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // This agent sees the image, and only once. It has no session.
        AIAgent copier = chatClient
            .AsAIAgent(name: "ReceiptCopier", instructions: "Copy all text from the image, line by line. Add nothing.")
            .WithTelemetry();

        DataContent image = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);
        AgentResponse copy = await copier.RunAsync(new ChatMessage(ChatRole.User, [image]), cancellationToken: cancellationToken);

        // This agent never sees the image. Its session holds only text.
        AIAgent reader = chatClient
            .AsAIAgent(
                name: "ReceiptReader",
                instructions: "Answer in one short sentence, only from the receipt. If the answer is not on it, say so.")
            .WithTelemetry();

        AgentSession session = await reader.CreateSessionAsync(cancellationToken);
        AgentResponse first = await reader.RunAsync($"Receipt:\n{copy.Text}\n\n{question}", session, cancellationToken: cancellationToken);
        AgentResponse second = await reader.RunAsync(followUp, session, cancellationToken: cancellationToken);

        return Results.Ok(new ReadOnceResponse(ReceiptAnswer.From(copy), ReceiptAnswer.From(first), ReceiptAnswer.From(second)));
    }
}

public record ReadOnceResponse(ReceiptAnswer Copy, ReceiptAnswer First, ReceiptAnswer FollowUp);

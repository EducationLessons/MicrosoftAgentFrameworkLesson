using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_06_MultiModels;

public static class FollowUpQuestion
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/follow-up-question", AskTwiceAsync);
    }

    private static async Task<IResult> AskTwiceAsync(
        string question, string followUp, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("Send a PNG or JPEG image.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ReceiptReader",
                instructions: "Answer in one short sentence, only from the attached receipt. If the answer is not on it, say so.")
            .WithTelemetry();

        DataContent image = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);
        ChatMessage message = new(ChatRole.User, [new TextContent(question), image]);

        // The session keeps the messages of this conversation, and the image is in the first one.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse first = await agent.RunAsync(message, session, cancellationToken: cancellationToken);

        // Only text this time. The agent adds the earlier messages, so the model sees the image again.
        AgentResponse second = await agent.RunAsync(followUp, session, cancellationToken: cancellationToken);

        // The same question without the session: the agent knows nothing about the image.
        AgentResponse noSession = await agent.RunAsync(followUp, cancellationToken: cancellationToken);

        return Results.Ok(new FollowUpQuestionResponse(ReceiptAnswer.From(first), ReceiptAnswer.From(second), ReceiptAnswer.From(noSession)));
    }
}

public record FollowUpQuestionResponse(ReceiptAnswer First, ReceiptAnswer FollowUp, ReceiptAnswer FollowUpWithoutSession);

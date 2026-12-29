// Bir görsel hakkında session ile takip sorusu sorar ve session olmadığında ne olduğunu gösterir.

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

    private async static Task<IResult> AskTwiceAsync(
        string question, string followUp, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("PNG ya da JPEG biçiminde bir görsel gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ReceiptReader",
                instructions: "Yalnızca ekteki fişe göre, tek bir kısa cümleyle cevap ver. Cevap fişte yoksa bunu söyle.")
            .WithTelemetry();

        DataContent image = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);
        ChatMessage message = new(ChatRole.User, [new TextContent(question), image]);

        // Session bu konuşmanın mesajlarını tutar ve görsel ilk mesajdadır.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse first = await agent.RunAsync(message, session, cancellationToken: cancellationToken);

        // Bu kez yalnızca metin. Agent önceki mesajları ekler, bu yüzden model görseli yeniden görür.
        AgentResponse second = await agent.RunAsync(followUp, session, cancellationToken: cancellationToken);

        // Aynı soru, session olmadan: agent görsel hakkında hiçbir şey bilmez.
        AgentResponse noSession = await agent.RunAsync(followUp, cancellationToken: cancellationToken);

        return Results.Ok(new FollowUpQuestionResponse(ReceiptAnswer.From(first), ReceiptAnswer.From(second), ReceiptAnswer.From(noSession)));
    }
}

public record FollowUpQuestionResponse(ReceiptAnswer First, ReceiptAnswer FollowUp, ReceiptAnswer FollowUpWithoutSession);

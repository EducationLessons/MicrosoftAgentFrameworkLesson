// Görseli bir agent'a yalnızca bir kez okutur, sonraki soruları çıkarılan metin üzerinden başka bir agent'a sorar.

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

    private async static Task<IResult> ReadThenAskAsync(
        string question, string followUp, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("PNG ya da JPEG biçiminde bir görsel gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // Bu agent görseli görür, hem de yalnızca bir kez. Session'ı yoktur.
        AIAgent copier = chatClient
            .AsAIAgent(name: "ReceiptCopier", instructions: "Görseldeki tüm metni satır satır kopyala. Hiçbir şey ekleme.")
            .WithTelemetry();

        DataContent image = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);
        AgentResponse copy = await copier.RunAsync(new ChatMessage(ChatRole.User, [image]), cancellationToken: cancellationToken);

        // Bu agent görseli hiç görmez. Session'ı yalnızca metin tutar.
        AIAgent reader = chatClient
            .AsAIAgent(
                name: "ReceiptReader",
                instructions: "Yalnızca fişe göre, tek bir kısa cümleyle cevap ver. Cevap fişte yoksa bunu söyle.")
            .WithTelemetry();

        AgentSession session = await reader.CreateSessionAsync(cancellationToken);
        AgentResponse first = await reader.RunAsync($"Receipt:\n{copy.Text}\n\n{question}", session, cancellationToken: cancellationToken);
        AgentResponse second = await reader.RunAsync(followUp, session, cancellationToken: cancellationToken);

        return Results.Ok(new ReadOnceResponse(ReceiptAnswer.From(copy), ReceiptAnswer.From(first), ReceiptAnswer.From(second)));
    }
}

public record ReadOnceResponse(ReceiptAnswer Copy, ReceiptAnswer First, ReceiptAnswer FollowUp);

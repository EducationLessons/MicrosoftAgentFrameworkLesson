// Bir dosyanın içeriğini DataContent ile soruyla aynı mesajda agent'a gönderir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes.Messages;

public static class SendAFile
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/send-a-file", RunAsync);
    }

    // İstek gövdesi, dosyanın kendisidir.
    private async static Task<IResult> RunAsync(string question, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg" or "application/pdf"))
        {
            return Results.Problem("PNG, JPEG ya da PDF biçiminde bir dosya gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        AIAgent agent = chatClient
            .AsAIAgent(name: "FileReader", instructions: "Yalnızca ekteki dosyaya göre, tek bir kısa cümleyle cevap ver.")
            .WithTelemetry();

        // DataContent, byte'ları ve media type'ı tutar.
        DataContent file = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);

        // Bir mesaj, iki içerik öğesi: soru ve dosya.
        ChatMessage message = new(ChatRole.User, [new TextContent(question), file]);

        AgentResponse response = await agent.RunAsync(message, cancellationToken: cancellationToken);

        return Results.Ok(new SendAFileResult(
            response.Text,
            [.. message.Contents.Select(content => content.GetType().Name)],
            file.MediaType,
            file.Data.Length));
    }
}

public record SendAFileResult(string Answer, string[] SentContents, string MediaType, int FileBytes);

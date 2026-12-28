using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes;

public static class SendAFile
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/send-a-file", RunAsync);
    }

    // The request body is the file itself.
    private static async Task<IResult> RunAsync(string question, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg" or "application/pdf"))
        {
            return Results.Problem("Send a PNG, a JPEG or a PDF file.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        AIAgent agent = chatClient
            .AsAIAgent(name: "FileReader", instructions: "Answer in one short sentence, only from the attached file.")
            .WithTelemetry();

        // DataContent holds the bytes and their media type.
        DataContent file = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);

        // One message, two content items: the question and the file.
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

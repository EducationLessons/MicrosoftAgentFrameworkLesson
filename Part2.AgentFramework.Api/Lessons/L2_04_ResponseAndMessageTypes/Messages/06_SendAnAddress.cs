// Bir görselin kendisini değil, yalnızca adresini UriContent ile agent'a gönderir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes.Messages;

public static class SendAnAddress
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/send-an-address", RunAsync);
    }

    private async static Task<IResult> RunAsync(string question, Uri address, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // UriContent yalnızca adresi tutar. Media type'ı dosya uzantısından bulur.
        UriContent image = new(address);

        // OpenAI istemcisi, görsel olmayan bir adresi hata vermeden atlar. Bu yüzden burada kontrol edin.
        if (!image.HasTopLevelMediaType("image"))
        {
            return Results.Problem("Adres .png gibi bir görsel uzantısıyla bitmelidir.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = chatClient
            .AsAIAgent(name: "ImageReader", instructions: "Yalnızca ekteki görsele göre, tek bir kısa cümleyle cevap ver.")
            .WithTelemetry();

        ChatMessage message = new(ChatRole.User, [new TextContent(question), image]);

        AgentResponse response = await agent.RunAsync(message, cancellationToken: cancellationToken);

        return Results.Ok(new SendAnAddressResult(
            response.Text,
            [.. message.Contents.Select(content => content.GetType().Name)],
            image.MediaType));
    }
}

public record SendAnAddressResult(string Answer, string[] SentContents, string MediaType);

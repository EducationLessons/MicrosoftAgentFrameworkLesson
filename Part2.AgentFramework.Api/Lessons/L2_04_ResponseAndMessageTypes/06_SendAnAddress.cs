using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes;

public static class SendAnAddress
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/send-an-address", RunAsync);
    }

    private static async Task<IResult> RunAsync(string question, Uri address, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // UriContent holds only the address. It finds the media type from the file extension.
        UriContent image = new(address);

        // The OpenAI client skips an address that is not an image, without an error. So check it here.
        if (!image.HasTopLevelMediaType("image"))
        {
            return Results.Problem("The address must end with an image extension, such as .png.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = chatClient
            .AsAIAgent(name: "ImageReader", instructions: "Answer in one short sentence, only from the attached image.")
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

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_06_MultiModels;

public static class CompareImages
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-images", CompareAsync);
    }

    private static async Task<CompareImagesResponse> CompareAsync(
        Uri first, Uri second, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "PhotoComparer",
                instructions: "Compare the two photos. Name one thing they share and one difference, each in one short sentence.")
            .WithTelemetry();

        // UriContent holds only the address. The model provider downloads the image, not this API.
        // The short texts give each image a name that the agent can use in its answer.
        ChatMessage message = new(ChatRole.User,
        [
            new TextContent("Photo A:"),
            new UriContent(first, "image/jpeg"),
            new TextContent("Photo B:"),
            new UriContent(second, "image/jpeg")
        ]);

        AgentResponse response = await agent.RunAsync(message, cancellationToken: cancellationToken);

        return new CompareImagesResponse(response.Text, response.Usage?.InputTokenCount);
    }
}

public record CompareImagesResponse(string Answer, long? InputTokens);

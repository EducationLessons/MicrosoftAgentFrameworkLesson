// İki görseli tek bir mesajda agent'a gönderir ve karşılaştırmasını ister.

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

    private async static Task<CompareImagesResponse> CompareAsync(
        Uri first, Uri second, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "PhotoComparer",
                instructions: "İki fotoğrafı karşılaştır. Bir ortak noktalarını ve bir farklarını, her birini tek bir kısa cümleyle söyle.")
            .WithTelemetry();

        // UriContent yalnızca adresi tutar. Görseli bu API değil, model sağlayıcısı indirir.
        // Kısa metinler, her görsele agent'ın cevabında kullanabileceği bir ad verir.
        ChatMessage message = new(ChatRole.User,
        [
            new TextContent("Fotoğraf A:"),
            new UriContent(first, "image/jpeg"),
            new TextContent("Fotoğraf B:"),
            new UriContent(second, "image/jpeg")
        ]);

        AgentResponse response = await agent.RunAsync(message, cancellationToken: cancellationToken);

        return new CompareImagesResponse(response.Text, response.Usage?.InputTokenCount);
    }
}

public record CompareImagesResponse(string Answer, long? InputTokens);

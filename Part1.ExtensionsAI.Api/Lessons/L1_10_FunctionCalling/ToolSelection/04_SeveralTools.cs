// Modele birden fazla tool verir; hangilerini hangi sırayla kullanacağına model karar verir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.ToolSelection;

public static class SeveralTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/several-tools", AskAsync);
    }

    private async static Task<SeveralToolsResponse> AskAsync(string question, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Model üç tool'u da görür ve seçer. Biz hiç "if" yazmayız.
        var options = new ChatOptions { Tools = [.. HrTools.All] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new SeveralToolsResponse(response.Text, ToolRounds.Read(response), response.Usage?.InputTokenCount);
    }
}

public record SeveralToolsResponse(string Answer, string[] ToolRounds, long? InputTokens);

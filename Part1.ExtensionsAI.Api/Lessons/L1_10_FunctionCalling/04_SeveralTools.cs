using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class SeveralTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/several-tools", AskAsync);
    }

    private static async Task<SeveralToolsResponse> AskAsync(string question, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The model sees all three tools and chooses. We do not write any "if".
        var options = new ChatOptions { Tools = [.. HrTools.All] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new SeveralToolsResponse(response.Text, ToolRounds.Read(response), response.Usage?.InputTokenCount);
    }
}

public record SeveralToolsResponse(string Answer, string[] ToolRounds, long? InputTokens);

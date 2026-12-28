using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class LoopLimit
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/loop-limit", AskAsync);
    }

    private static async Task<LoopLimitResponse> AskAsync(string question, [FromKeyedServices("function-calling-one-round")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The same code as in SeveralTools. Only the chat client is different: it allows one round of tools.
        var options = new ChatOptions { Tools = [.. HrTools.All] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new LoopLimitResponse(response.Text, ToolRounds.Read(response));
    }
}

public record LoopLimitResponse(string Answer, string[] ToolRounds);

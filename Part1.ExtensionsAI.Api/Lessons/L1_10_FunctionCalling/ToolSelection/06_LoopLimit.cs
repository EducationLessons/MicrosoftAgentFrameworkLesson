// Bir istekteki tool turlarının sayısını sınırlayınca cevabın nasıl değiştiğini gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.ToolSelection;

public static class LoopLimit
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/loop-limit", AskAsync);
    }

    private async static Task<LoopLimitResponse> AskAsync(string question, [FromKeyedServices("function-calling-one-round")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // SeveralTools ile aynı kod. Yalnızca chat client farklıdır: tek bir tool turuna izin verir.
        var options = new ChatOptions { Tools = [.. HrTools.All] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new LoopLimitResponse(response.Text, ToolRounds.Read(response));
    }
}

public record LoopLimitResponse(string Answer, string[] ToolRounds);

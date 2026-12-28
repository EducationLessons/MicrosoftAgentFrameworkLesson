using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class StopSequences
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stop-sequences", AskAsync);
    }

    private static async Task<StopSequencesResponse> AskAsync(
        string question, string? model, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The model should stop before it writes step 4. Not every model follows this option.
        var options = new ChatOptions
        {
            Instructions = "Answer with a numbered list. Keep each step short.",
            ModelId = model,
            StopSequences = ["4."]
        };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new StopSequencesResponse(response.Text, response.ModelId, response.FinishReason?.Value);
    }
}

public record StopSequencesResponse(string Answer, string? Model, string? FinishReason);

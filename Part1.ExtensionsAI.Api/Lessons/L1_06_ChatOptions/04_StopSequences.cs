// StopSequences ile model belirli bir metni yazacağı anda cevabı durdurur.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class StopSequences
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stop-sequences", AskAsync);
    }

    private async static Task<StopSequencesResponse> AskAsync(
        string question, string? model, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Model 4. adımı yazmadan durmalıdır. Her model bu seçeneğe uymaz.
        var options = new ChatOptions
        {
            Instructions = "Numaralı bir listeyle cevap ver. Her adımı kısa tut.",
            ModelId = model,
            StopSequences = ["4."]
        };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new StopSequencesResponse(response.Text, response.ModelId, response.FinishReason?.Value);
    }
}

public record StopSequencesResponse(string Answer, string? Model, string? FinishReason);

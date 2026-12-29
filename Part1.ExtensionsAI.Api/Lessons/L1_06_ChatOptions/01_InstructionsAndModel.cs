// ChatOptions ile tek bir çağrının talimatlarını ve modelini değiştirir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class InstructionsAndModel
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/instructions-and-model", AskAsync);
    }

    private async static Task<IResult> AskAsync(
        string? question, string? instructions, string? model, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Bu seçenekler yalnızca bu çağrıya aittir. null kalan bir seçenek hiçbir şeyi değiştirmez.
        var options = new ChatOptions
        {
            Instructions = instructions,
            ModelId = model
        };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new InstructionsAndModelResponse(response.Text, response.ModelId));
    }
}

public record InstructionsAndModelResponse(string Answer, string? Model);

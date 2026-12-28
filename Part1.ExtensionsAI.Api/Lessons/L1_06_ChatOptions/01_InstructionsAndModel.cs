using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class InstructionsAndModel
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/instructions-and-model", AskAsync);
    }

    private static async Task<IResult> AskAsync(
        string? question, string? instructions, string? model, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // These options belong to this one call. An option that stays null changes nothing.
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

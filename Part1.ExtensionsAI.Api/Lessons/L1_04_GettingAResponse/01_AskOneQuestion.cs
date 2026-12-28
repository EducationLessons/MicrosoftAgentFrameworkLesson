using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;

public static class AskOneQuestion
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-one-question", AskAsync);
    }

    private static async Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Waits until the model has finished, then returns the full answer.
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new AskOneQuestionResponse(response.Text));
    }
}

public record AskOneQuestionResponse(string Answer);

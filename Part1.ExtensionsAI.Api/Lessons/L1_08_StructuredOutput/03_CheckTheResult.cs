using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput;

public static class CheckTheResult
{
    private const int MaxMinutes = 30;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/check-the-result", CreateChecklistAsync);
    }

    private static async Task<IResult> CreateChecklistAsync(
        string problem, int? maxOutputTokens, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var options = new ChatOptions
        {
            Instructions = "Write a checklist that helps an office employee with an IT problem.",
            MaxOutputTokens = maxOutputTokens,
            // Asks the provider to enforce the schema. The library does not do this by default.
            AdditionalProperties = new() { ["strict"] = true }
        };

        ChatResponse<Checklist> response = await chatClient.GetResponseAsync<Checklist>(
            problem, options, cancellationToken: cancellationToken);

        // Check 1: is it a checklist at all? Result would throw here, TryGetResult returns false.
        if (!response.TryGetResult(out Checklist? checklist) || checklist.Steps is not { Count: > 0 })
        {
            return Results.Problem(
                $"The model did not return a complete checklist. Finish reason: {response.FinishReason}.",
                statusCode: StatusCodes.Status502BadGateway);
        }

        // Check 2: does it follow our own rule? The model does not know this rule.
        int totalMinutes = checklist.Steps.Sum(step => step.Minutes);
        if (totalMinutes > MaxMinutes)
        {
            return Results.Problem(
                $"The checklist takes {totalMinutes} minutes. Send this problem to a technician.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return Results.Ok(checklist);
    }
}

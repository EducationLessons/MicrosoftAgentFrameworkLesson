using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;

public static class AskYesOrNo
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-yes-or-no", AskAsync);
    }

    private static async Task<IResult> AskAsync(string? ticket, IDecisionClient decisionClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(ticket))
        {
            return Results.Problem("The 'ticket' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        var question = new BinaryDecisionQuestion("refund", "Is the customer asking for a refund?");

        DecisionResponse response = await decisionClient.GetDecisionAsync(ticket, [question], cancellationToken: cancellationToken);

        // The answer is a number from 0 (no) to 1 (yes). It is null when the model did not answer.
        double? probability = (response.GetAnswer("refund") as BinaryDecisionAnswer)?.TrueProbability;

        return Results.Ok(new AskYesOrNoResponse(probability, response.Usage?.InputTokenCount));
    }
}

public record AskYesOrNoResponse(double? RefundProbability, long? InputTokens);

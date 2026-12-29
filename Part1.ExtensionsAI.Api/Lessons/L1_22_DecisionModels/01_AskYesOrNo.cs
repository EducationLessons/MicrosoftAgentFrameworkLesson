// Bir karar modeline evet/hayır sorusu sorar ve cevabı olasılık olarak alır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_DecisionModels;

public static class AskYesOrNo
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-yes-or-no", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? ticket, IDecisionClient decisionClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(ticket))
        {
            return Results.Problem("'ticket' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        var question = new BinaryDecisionQuestion("refund", "Müşteri para iadesi mi istiyor?");

        DecisionResponse response = await decisionClient.GetDecisionAsync(ticket, [question], cancellationToken: cancellationToken);

        // Cevap 0 (hayır) ile 1 (evet) arasında bir sayıdır. Model cevap vermediyse null olur.
        double? probability = (response.GetAnswer("refund") as BinaryDecisionAnswer)?.TrueProbability;

        return Results.Ok(new AskYesOrNoResponse(probability, response.Usage?.InputTokenCount));
    }
}

public record AskYesOrNoResponse(double? RefundProbability, long? InputTokens);

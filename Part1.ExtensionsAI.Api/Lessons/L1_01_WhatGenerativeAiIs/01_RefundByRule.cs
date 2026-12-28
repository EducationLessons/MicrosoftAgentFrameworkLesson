namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs;

public static class RefundByRule
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/refund-by-rule", Check);
    }

    private static IResult Check(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("The 'message' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Classic software: a developer writes the rule.
        bool isRefundRequest = message.Contains("refund", StringComparison.OrdinalIgnoreCase);

        return Results.Ok(new RefundByRuleResponse(isRefundRequest ? "Yes" : "No"));
    }
}

public record RefundByRuleResponse(string Answer);

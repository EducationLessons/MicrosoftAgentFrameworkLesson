// Klasik yazılımda bir mesajın iade isteği olup olmadığına, geliştiricinin yazdığı sabit bir kuralla karar verir.

namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs.RefundDecision;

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
            return Results.Problem("'message' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Klasik yazılım: kuralı geliştirici yazar.
        bool isRefundRequest = message.Contains("iade", StringComparison.OrdinalIgnoreCase);

        return Results.Ok(new RefundByRuleResponse(isRefundRequest ? "Evet" : "Hayır"));
    }
}

public record RefundByRuleResponse(string Answer);

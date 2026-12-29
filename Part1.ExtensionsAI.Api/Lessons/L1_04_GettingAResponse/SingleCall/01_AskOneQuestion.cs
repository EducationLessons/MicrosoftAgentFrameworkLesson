// GetResponseAsync ile modele tek bir soru sorar ve cevabın tamamını bekler.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse.SingleCall;

public static class AskOneQuestion
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-one-question", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Model bitirene kadar bekler, sonra cevabın tamamını döndürür.
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new AskOneQuestionResponse(response.Text));
    }
}

public record AskOneQuestionResponse(string Answer);

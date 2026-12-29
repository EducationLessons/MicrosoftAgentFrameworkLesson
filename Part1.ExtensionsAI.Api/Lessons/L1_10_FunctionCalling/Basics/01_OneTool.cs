// Modele tek bir C# metodunu tool olarak verir; model gerektiğinde bu metodu ister.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Basics;

public static class OneTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/one-tool", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Model bu metodu isteyebilir. Chat client metodu çalıştırır ve sonucu geri gönderir.
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(BookPriceTool.GetBookPrice)] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new OneToolResponse(response.Text));
    }
}

public record OneToolResponse(string Answer);

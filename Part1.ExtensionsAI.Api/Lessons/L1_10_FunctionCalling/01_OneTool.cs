using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class OneTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/one-tool", AskAsync);
    }

    private static async Task<IResult> AskAsync(string? question, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // The model may ask for this method. The chat client runs it and sends the result back.
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(BookPriceTool.GetBookPrice)] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new OneToolResponse(response.Text));
    }
}

public record OneToolResponse(string Answer);

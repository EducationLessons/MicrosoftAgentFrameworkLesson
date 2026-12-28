using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput;

public static class ClassifyMessage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/classify-message", ClassifyAsync);
    }

    private static async Task<IResult> ClassifyAsync(string? message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("The 'message' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // The type argument tells the model which answers are allowed.
        ChatResponse<TicketCategory> response = await chatClient.GetResponseAsync<TicketCategory>(
            $"Which IT area does this message belong to? {message}", cancellationToken: cancellationToken);

        // Text is the JSON that the model wrote. Result is the same answer as a C# value.
        return Results.Ok(new ClassifyMessageResponse(response.Result, response.Text));
    }
}

public record ClassifyMessageResponse(TicketCategory Category, string ModelText);

[JsonConverter(typeof(JsonStringEnumConverter<TicketCategory>))]
public enum TicketCategory
{
    Hardware,
    Software,
    Network,
    Account,
    Other
}

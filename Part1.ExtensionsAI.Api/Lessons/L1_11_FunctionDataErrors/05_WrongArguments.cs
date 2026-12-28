using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class WrongArguments
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/wrong-arguments", CallAsync);
    }

    // No model here: you send the arguments, in the same JSON form that a model sends them.
    private static async Task<WrongArgumentsResponse> CallAsync(Dictionary<string, object?> arguments, CancellationToken cancellationToken)
    {
        bool methodStarted = false;
        AIFunction countParcels = AIFunctionFactory.Create(
            (int year) =>
            {
                methodStarted = true;
                return $"Counting the parcels of {year}.";
            },
            "CountParcels");

        try
        {
            object? result = await countParcels.InvokeAsync(new AIFunctionArguments(arguments), cancellationToken);
            return new WrongArgumentsResponse(methodStarted, result?.ToString(), null);
        }
        catch (Exception exception)
        {
            return new WrongArgumentsResponse(methodStarted, null, $"{exception.GetType().Name}: {exception.Message}");
        }
    }
}

public record WrongArgumentsResponse(bool MethodStarted, string? Result, string? Error);

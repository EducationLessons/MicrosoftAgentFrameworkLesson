// Bir tool'a yanlış ya da eksik argüman gönderildiğinde ne olduğunu model kullanmadan gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.ErrorHandling;

public static class WrongArguments
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/wrong-arguments", CallAsync);
    }

    // Burada model yok: argümanları, bir modelin göndereceği JSON biçiminde siz gönderirsiniz.
    private async static Task<WrongArgumentsResponse> CallAsync(Dictionary<string, object?> arguments, CancellationToken cancellationToken)
    {
        bool methodStarted = false;
        AIFunction countParcels = AIFunctionFactory.Create(
            (int year) =>
            {
                methodStarted = true;
                return $"{year} yılının kargoları sayılıyor.";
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

// Modele yalnızca güvenli ve işe yarar hata mesajları gönderir, ayrıntıları ise log'a yazar.

using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.ErrorHandling;

public static partial class SafeErrors
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/safe-errors", AskAsync);
    }

    private async static Task<SafeErrorsResponse> AskAsync(string question, IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        ILogger logger = loggerFactory.CreateLogger("SafeErrors");
        IChatClient toolClient = chatClient.AsBuilder()
            .UseFunctionInvocation(configure: client => client.FunctionInvoker = (context, token) => RunToolAsync(context, logger, token))
            .Build();

        ChatResponse response = await toolClient.GetResponseAsync(question, new ChatOptions { Tools = [.. ParcelTools.All] }, cancellationToken);

        return new SafeErrorsResponse(ToolSteps.Read(response), response.Text);
    }

    // Normal tool çağrısının yerine çalışır. Modelin gördüğü şey, döndürdüğü metindir.
    private async static ValueTask<object?> RunToolAsync(FunctionInvocationContext context, ILogger logger, CancellationToken cancellationToken)
    {
        try
        {
            return await context.Function.InvokeAsync(context.Arguments, cancellationToken);
        }
        catch (ParcelInputException exception)
        {
            // Bu mesajı model için biz yazdık, bu yüzden göndermek güvenlidir.
            return $"Error: {exception.Message}";
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException)
        {
            // Eksik ya da yanlış argümanlar. Exception'ın metni değil, bizim kendi metnimiz.
            LogToolFailed(logger, context.Function.Name, exception);
            return "Hata: Argümanlar bu tool'un şemasına uymuyor. Kontrol edip yeniden dene.";
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Ayrıntılar bizim log'umuza gider. Model yalnızca yeniden denemenin işe yaramayacağını öğrenir.
            LogToolFailed(logger, context.Function.Name, exception);
            return "Hata: Bu tool şu anda kullanılamıyor. Yeniden deneme.";
        }
    }

    [LoggerMessage(LogLevel.Error, "{Tool} tool'u başarısız oldu")]
    private static partial void LogToolFailed(ILogger logger, string tool, Exception exception);
}

public record SafeErrorsResponse(string[] ToolSteps, string Answer);

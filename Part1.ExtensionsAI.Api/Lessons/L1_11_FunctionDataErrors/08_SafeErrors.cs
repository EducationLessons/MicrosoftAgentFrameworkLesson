using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static partial class SafeErrors
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/safe-errors", AskAsync);
    }

    private static async Task<SafeErrorsResponse> AskAsync(string question, IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        ILogger logger = loggerFactory.CreateLogger("SafeErrors");
        IChatClient toolClient = chatClient.AsBuilder()
            .UseFunctionInvocation(configure: client => client.FunctionInvoker = (context, token) => RunToolAsync(context, logger, token))
            .Build();

        ChatResponse response = await toolClient.GetResponseAsync(question, new ChatOptions { Tools = [.. ParcelTools.All] }, cancellationToken);

        return new SafeErrorsResponse(ToolSteps.Read(response), response.Text);
    }

    // Runs instead of the normal tool call. The text it returns is what the model sees.
    private static async ValueTask<object?> RunToolAsync(FunctionInvocationContext context, ILogger logger, CancellationToken cancellationToken)
    {
        try
        {
            return await context.Function.InvokeAsync(context.Arguments, cancellationToken);
        }
        catch (ParcelInputException exception)
        {
            // We wrote this message for the model, so it is safe to send.
            return $"Error: {exception.Message}";
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException)
        {
            // Missing or wrong arguments. Our own text, not the text of the exception.
            LogToolFailed(logger, context.Function.Name, exception);
            return "Error: The arguments do not match the schema of this tool. Check them and try again.";
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The details go to our log. The model only learns that a retry does not help.
            LogToolFailed(logger, context.Function.Name, exception);
            return "Error: This tool is not available now. Do not try again.";
        }
    }

    [LoggerMessage(LogLevel.Error, "The tool {Tool} failed")]
    private static partial void LogToolFailed(ILogger logger, string tool, Exception exception);
}

public record SafeErrorsResponse(string[] ToolSteps, string Answer);

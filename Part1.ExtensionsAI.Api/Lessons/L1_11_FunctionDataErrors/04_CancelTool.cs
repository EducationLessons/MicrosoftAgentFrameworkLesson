using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class CancelTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cancel-tool", AskAsync).RequireAuthorization();
    }

    private static async Task<IResult> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Stops when the caller disconnects, and also after eight seconds.
        using var timeLimit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeLimit.CancelAfter(TimeSpan.FromSeconds(8));

        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(CreateYearReport)] };
        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build();
        var watch = Stopwatch.StartNew();

        try
        {
            ChatResponse response = await toolClient.GetResponseAsync(question, options, timeLimit.Token);
            return Results.Ok(new CancelToolResponse(response.Text));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Results.Problem($"Stopped after {watch.Elapsed.TotalSeconds:F0} seconds.", statusCode: StatusCodes.Status504GatewayTimeout);
        }
    }

    // The library fills in cancellationToken with the token that was given to GetResponseAsync.
    [Description("Creates the yearly report of the shop.")]
    private static async Task<string> CreateYearReport(int year, CancellationToken cancellationToken)
    {
        // Stands for slow work. Without the token it would run for the full 30 seconds.
        await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
        return $"The report for {year} is ready.";
    }
}

public record CancelToolResponse(string Answer);

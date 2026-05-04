using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Demonstrates cooperative cancellation with CancellationToken.
/// When the MCP client cancels a request (e.g., user stops the LLM), the SDK injects a
/// triggered CancellationToken. If an OperationCanceledException is raised for THAT token,
/// the SDK re-throws it instead of converting it to a tool error — the request simply ends.
///
/// Note: Task.Delay and many async APIs already throw OperationCanceledException automatically
/// when the CancellationToken is triggered.
/// </summary>
internal class CancellationTools
{
    [McpServerTool]
    [Description("Simulates a long-running task (5 seconds). Supports cooperative cancellation — cancel the request to stop early.")]
    public static async Task<string> LongRunningTask(CancellationToken cancellationToken)
    {
        // Task.Delay respects cancellationToken automatically.
        // If the token is cancelled, OperationCanceledException is thrown and re-thrown by the SDK.
        await Task.Delay(5_000, cancellationToken);

        return "Long-running task completed successfully.";
    }

    [McpServerTool]
    [Description("Processes items one by one with a delay. Cancel mid-way to stop early without a tool error.")]
    public static async Task<string> ProcessItems(int count, CancellationToken cancellationToken)
    {
        var results = new List<string>();

        for (int i = 1; i <= count; i++)
        {
            // ThrowIfCancellationRequested raises OperationCanceledException directly.
            // The SDK detects it was caused by the injected token and re-throws it.
            cancellationToken.ThrowIfCancellationRequested();

            await Task.Delay(500, cancellationToken);
            results.Add($"Item {i} processed");
        }

        return string.Join("\n", results);
    }

    [McpServerTool]
    [Description("Downloads data in chunks. Demonstrates passing CancellationToken into downstream async calls.")]
    public static async Task<string> DownloadData(string url, CancellationToken cancellationToken)
    {
        using var client = new HttpClient();
        // HttpClient.GetStringAsync forwards the token — cancellation propagates naturally.
        var content = await client.GetStringAsync(url, cancellationToken);
        return $"Downloaded {content.Length} characters from {url}.";
    }
}

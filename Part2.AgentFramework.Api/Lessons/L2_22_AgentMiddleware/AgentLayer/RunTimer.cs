// Bir çalıştırmanın süresini log'a yazan agent run middleware'i: biri normal, biri streaming için.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.AgentLayer;

public partial class RunTimer(ILogger<RunTimer> logger)
{
    // RunAsync için. innerAgent, sıradaki katmandır.
    public async Task<AgentResponse> MeasureAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, CancellationToken cancellationToken)
    {
        long start = Stopwatch.GetTimestamp();

        AgentResponse response = await innerAgent.RunAsync(messages, session, options, cancellationToken);

        LogRun(innerAgent.Name, "Normal", (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        return response;
    }

    // RunStreamingAsync için. Her güncellemeyi bekletmeden iletir.
    public async IAsyncEnumerable<AgentResponseUpdate> MeasureStreamingAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        long start = Stopwatch.GetTimestamp();

        await foreach (AgentResponseUpdate update in innerAgent.RunStreamingAsync(messages, session, options, cancellationToken))
        {
            yield return update;
        }

        LogRun(innerAgent.Name, "Streaming", (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }

    [LoggerMessage(LogLevel.Information, "{Agent}: {Kind} çalıştırma {Milliseconds} ms sürdü")]
    private partial void LogRun(string? agent, string kind, long milliseconds);
}

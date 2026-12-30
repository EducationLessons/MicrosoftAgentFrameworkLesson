// Dersin takımlarını çalıştırır; her agent'ın süresini, token sayısını ve cevabını ölçer.

using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_34_SequentialAndConcurrent;

internal static class TeamRunner
{
    // Bir agent takımını çalıştırır ve ölçer. Bir agent hata verirse null döner.
    public static async Task<TeamRun?> RunAsync(Workflow workflow, string input, CancellationToken cancellationToken)
    {
        var watch = Stopwatch.StartNew();
        var started = new Dictionary<string, long>();
        var finished = new Dictionary<string, long>();
        var updates = new List<AgentResponseUpdateEvent>();
        List<ChatMessage> answer = [];

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            workflow, new ChatMessage(ChatRole.User, input), cancellationToken: cancellationToken);

        // Agent'lar bu token'ı bekler. emitEvents: true, metinlerini ve token sayılarını event olarak görünür yapar.
        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            switch (workflowEvent)
            {
                case ExecutorInvokedEvent { Data: TurnToken } invoked:
                    started[invoked.ExecutorId] = watch.ElapsedMilliseconds;
                    break;
                case AgentResponseUpdateEvent update:
                    updates.Add(update);
                    finished[update.ExecutorId] = watch.ElapsedMilliseconds;
                    break;
                // Kalıbın son adımı, bütün takımın sonucunu gönderir.
                case WorkflowOutputEvent output when output.Is(out List<ChatMessage>? messages):
                    answer = messages;
                    break;
                case WorkflowErrorEvent:
                    return null;
            }
        }

        AgentStep[] steps =
        [
            .. updates.GroupBy(update => update.ExecutorId).Select(group =>
            {
                AgentResponse response = group.Select(update => update.Update).ToAgentResponse();

                return new AgentStep(
                    response.Messages[^1].AuthorName, started[group.Key], finished[group.Key],
                    response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount, response.Text);
            })
        ];

        return new TeamRun(
            steps,
            [.. answer.Select(message => $"{message.AuthorName ?? message.Role.Value}: {message.Text}")],
            new Cost(watch.ElapsedMilliseconds, steps.Sum(step => step.InputTokens), steps.Sum(step => step.OutputTokens)));
    }
}

public record TeamRun(AgentStep[] Steps, string[] Result, Cost Total);

public record AgentStep(string? Agent, long StartedAtMs, long FinishedAtMs, long? InputTokens, long? OutputTokens, string Text);

public record Cost(long Milliseconds, long? InputTokens, long? OutputTokens);

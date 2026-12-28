using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes;

public static class FinishReason
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/finish-reason", RunWithLimitAsync);
    }

    private static async Task<FinishReasonResult> RunWithLimitAsync(
        string question, int maxTokens, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(name: "Helper", instructions: "Explain the topic in about 100 words.")
            .WithTelemetry();

        var options = new ChatClientAgentRunOptions(new ChatOptions { MaxOutputTokens = maxTokens });
        AgentResponse response = await agent.RunAsync(question, options: options, cancellationToken: cancellationToken);

        // A cut-off answer throws no exception. The finish reason is the only sign.
        bool isComplete = response.FinishReason == ChatFinishReason.Stop;

        return new FinishReasonResult(isComplete, response.FinishReason?.Value, response.Usage?.OutputTokenCount, response.Text);
    }
}

public record FinishReasonResult(bool IsComplete, string? FinishReason, long? OutputTokens, string Text);

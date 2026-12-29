// Agent'ın cevabının tamamlandığını mı yoksa sınır yüzünden kesildiğini mi FinishReason'dan anlar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes.Responses;

public static class FinishReason
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/finish-reason", RunWithLimitAsync);
    }

    private async static Task<FinishReasonResult> RunWithLimitAsync(
        string question, int maxTokens, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(name: "Helper", instructions: "Konuyu yaklaşık 100 kelimeyle açıkla.")
            .WithTelemetry();

        var options = new ChatClientAgentRunOptions(new ChatOptions { MaxOutputTokens = maxTokens });
        AgentResponse response = await agent.RunAsync(question, options: options, cancellationToken: cancellationToken);

        // Kesilen cevap exception fırlatmaz. Tek işaret finish reason'dır.
        bool isComplete = response.FinishReason == ChatFinishReason.Stop;

        return new FinishReasonResult(isComplete, response.FinishReason?.Value, response.Usage?.OutputTokenCount, response.Text);
    }
}

public record FinishReasonResult(bool IsComplete, string? FinishReason, long? OutputTokens, string Text);

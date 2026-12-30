// Aynı soruyu normal tool çağrılarıyla ve CodeAct ile sorar; model çağrılarını, token'ları ve süreyi karşılaştırır.

using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hyperlight;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_16_CodeAct;

public static class CompareWithToolCalls
{
    private const string Instructions = "Toplantı planlamaya yardım et. Kısa bir listeyle, kod yazmadan cevap ver.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-with-tool-calls", AskBothAsync);
    }

    private async static Task<Comparison> AskBothAsync(string question, IChatClient chatClient, HyperlightCodeActProvider codeAct, CancellationToken cancellationToken)
    {
        // Model iki metodu kendisi çağırır: her bilgi için ayrı bir tool çağrısı.
        AIAgent withTools = chatClient
            .AsAIAgent(name: "WithTools", instructions: Instructions, tools: [.. RoomTools.Create()])
            .WithTelemetry();

        // Model bir program yazar, aynı iki metodu program çağırır.
        AIAgent withCode = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "WithCode",
                ChatOptions = new ChatOptions
                {
                    Instructions = $"{Instructions} Tüm verileri alan ve sonucu print ile yazdıran tek bir Python programı çalıştır."
                },
                AIContextProviders = [codeAct]
            })
            .WithTelemetry();

        return new Comparison(
            await MeasureAsync(withTools, question, cancellationToken),
            await MeasureAsync(withCode, question, cancellationToken));
    }

    private async static Task<RunCost> MeasureAsync(AIAgent agent, string question, CancellationToken cancellationToken)
    {
        long start = Stopwatch.GetTimestamp();
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
        TimeSpan time = Stopwatch.GetElapsedTime(start);

        return new RunCost(
            response.Text,
            ModelCalls: response.Messages.Count(message => message.Role == ChatRole.Assistant),
            ToolCalls: response.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>().Count(),
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount,
            (int)time.TotalMilliseconds);
    }
}

public record Comparison(RunCost WithTools, RunCost WithCode);

public record RunCost(string Answer, int ModelCalls, int ToolCalls, long? InputTokens, long? OutputTokens, int Milliseconds);

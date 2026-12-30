// Streaming'de her parçayı ayrı ayrı maskelemenin neden çalışmadığını gösterir.

using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.ResultOverrides;

public static class MaskStreaming
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/mask-streaming", CompareAsync);
    }

    private async static Task<MaskStreamingResponse> CompareAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Yanlış: numara parça parça gelir ve hiçbir parça tek başına eşleşmez.
        AIAgent eachUpdate = ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: MaskAsync, runStreamingFunc: MaskEachUpdateAsync)
            .Build()
            .WithTelemetry();

        // Doğru: streaming fonksiyonu olmayınca MaskAsync önce cevabın tamamını alır.
        AIAgent wholeAnswer = ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: MaskAsync, runStreamingFunc: null)
            .Build()
            .WithTelemetry();

        return new MaskStreamingResponse(
            await ReadTextUpdatesAsync(eachUpdate, question, cancellationToken),
            await ReadTextUpdatesAsync(wholeAnswer, question, cancellationToken));
    }

    private async static Task<AgentResponse> MaskAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, CancellationToken cancellationToken)
    {
        AgentResponse response = await innerAgent.RunAsync(messages, session, options, cancellationToken);
        response.Messages = PhoneMask.Mask(response.Messages);
        return response;
    }

    private async static IAsyncEnumerable<AgentResponseUpdate> MaskEachUpdateAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (AgentResponseUpdate update in innerAgent.RunStreamingAsync(messages, session, options, cancellationToken))
        {
            yield return update.Text.Length == 0 ? update : new AgentResponseUpdate(update.Role, PhoneMask.Mask(update.Text));
        }
    }

    private async static Task<string[]> ReadTextUpdatesAsync(AIAgent agent, string question, CancellationToken cancellationToken)
    {
        return await agent.RunStreamingAsync(question, cancellationToken: cancellationToken)
            .Select(update => update.Text)
            .Where(text => text.Length > 0)
            .ToArrayAsync(cancellationToken);
    }
}

public record MaskStreamingResponse(string[] MaskEachUpdate, string[] MaskWholeAnswer);

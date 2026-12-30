// Bir değerlendirmenin model çağrılarını sayar ve çok fazla olursa değerlendirmeyi durdurur.

using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

// Dispose etmeyin: arkasındaki ortak chat client'ı da dispose eder.
public sealed class ModelCallBudget(IChatClient innerClient, int maxCalls) : DelegatingChatClient(innerClient)
{
    public ModelUsage Usage { get; private set; } = new(0, 0, 0);

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (Usage.ModelCalls >= maxCalls)
        {
            throw new InvalidOperationException($"Değerlendirme {maxCalls} model çağrısından fazlasını istiyor. Durduruldu.");
        }

        ChatResponse response = await base.GetResponseAsync(messages, options, cancellationToken);

        Usage = new ModelUsage(
            Usage.ModelCalls + 1,
            Usage.InputTokens + (response.Usage?.InputTokenCount ?? 0),
            Usage.OutputTokens + (response.Usage?.OutputTokenCount ?? 0));

        return response;
    }
}

public record ModelUsage(int ModelCalls, long InputTokens, long OutputTokens);

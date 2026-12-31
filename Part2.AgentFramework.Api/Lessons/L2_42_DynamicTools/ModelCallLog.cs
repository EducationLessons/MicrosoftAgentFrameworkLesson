// Bir çalıştırmadaki her model çağrısının hangi tool'larla gittiğini ve kaç input token harcadığını kaydeder.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_42_DynamicTools;

public sealed class ModelCallLog
{
    private readonly List<ModelCall> _calls = [];

    public IReadOnlyList<ModelCall> Calls => _calls;

    // Chat client'ın önüne bir middleware koyar. Agent'ın function loop'u bunun üstünde çalışır.
    public IChatClient Wrap(IChatClient chatClient)
    {
        return chatClient.AsBuilder().Use(RecordAsync, null).Build();
    }

    private async Task<ChatResponse> RecordAsync(IEnumerable<ChatMessage> messages, ChatOptions? options, IChatClient innerClient, CancellationToken cancellationToken)
    {
        // Liste çağrıdan sonra değişebilir, bu yüzden adlar çağrıdan önce okunur.
        string[] tools = [.. options?.Tools?.Select(tool => tool.Name) ?? []];

        ChatResponse response = await innerClient.GetResponseAsync(messages, options, cancellationToken);

        // Modelin bu çağrıda istediği tool'lar.
        string[] asked = [.. response.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>().Select(call => call.Name)];

        _calls.Add(new ModelCall(_calls.Count + 1, tools, asked, response.Usage?.InputTokenCount ?? 0));

        return response;
    }
}

// Tek bir model çağrısı: gönderilen tool'lar, modelin istediği tool'lar ve input token sayısı.
public record ModelCall(int Number, string[] Tools, string[] Asked, long InputTokens);

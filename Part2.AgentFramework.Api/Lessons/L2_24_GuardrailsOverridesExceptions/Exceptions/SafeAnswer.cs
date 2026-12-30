// Çalıştırma hata verirse hatayı log'a yazar ve çağırana hazır bir cevap döndürür.

using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Exceptions;

public partial class SafeAnswer(ILogger<SafeAnswer> logger)
{
    private const string Text = "Üzgünüm, şu anda cevap veremiyorum. Lütfen daha sonra yeniden deneyin.";

    // Çağıranın bu cevabı gerçek bir cevaptan ayırmasını sağlar.
    public static ChatFinishReason Failed { get; } = new("failed");

    public async Task<AgentResponse> RunAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, CancellationToken cancellationToken)
    {
        try
        {
            return await innerAgent.RunAsync(messages, session, options, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogRunError(exception, innerAgent.Name);
            return new AgentResponse(new ChatMessage(ChatRole.Assistant, Text)) { FinishReason = Failed };
        }
    }

    public async IAsyncEnumerable<AgentResponseUpdate> RunStreamingAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await using IAsyncEnumerator<AgentResponseUpdate> updates =
            innerAgent.RunStreamingAsync(messages, session, options, cancellationToken).GetAsyncEnumerator(cancellationToken);
        bool failed = false;

        while (true)
        {
            // C#, catch'i olan bir try bloğunda yield return'e izin vermez; bu yüzden yalnızca okuma içeridedir.
            try
            {
                if (!await updates.MoveNextAsync())
                {
                    break;
                }
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                LogRunError(exception, innerAgent.Name);
                failed = true;
                break;
            }

            yield return updates.Current;
        }

        if (failed)
        {
            yield return new AgentResponseUpdate(ChatRole.Assistant, Text) { FinishReason = Failed, MessageId = Guid.NewGuid().ToString("N") };
        }
    }

    [LoggerMessage(LogLevel.Error, "{Agent} çalıştırması hata verdi")]
    private partial void LogRunError(Exception exception, string? agent);
}

// Paketin istediği provider: bu ders Microsoft Foundry kullanmaz, bu yüzden neredeyse boştur.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows.Declarative;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_33_DeclarativeWorkflows;

// Paket, konuşmalar ve Foundry gibi bir serviste duran agent'lar için bir provider ister.
// Bu workflow'larda öyle bir agent yoktur ve konuşma hiç okunmaz. Bu yüzden yapılacak pek bir şey kalmaz.
internal sealed class LocalConversations : ResponseAgentProvider
{
    // Her çalıştırmanın başında bir kez çağrılır.
    public override Task<string> CreateConversationAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Guid.NewGuid().ToString("N"));
    }

    // Çalıştırmanın girdisiyle çağrılır. Workflow girdiyi kendisi System.LastMessage olarak saklar.
    public override Task<ChatMessage> CreateMessageAsync(string conversationId, ChatMessage conversationMessage, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(conversationMessage);
    }

    // Diğer üç metot, bu YAML dosyalarının kullanmadığı action'lar içindir.
    public override Task<ChatMessage> GetMessageAsync(string conversationId, string messageId, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("Bu uygulama konuşmaları saklamaz.");
    }

    public override IAsyncEnumerable<ChatMessage> GetMessagesAsync(string conversationId, int? limit = null, string? after = null, string? before = null, bool newestFirst = false, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("Bu uygulama konuşmaları saklamaz.");
    }

    public override IAsyncEnumerable<AgentResponseUpdate> InvokeAgentAsync(string agentId, string? agentVersion, string? conversationId, IEnumerable<ChatMessage>? messages, IDictionary<string, object?>? inputArguments, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("Agent'ı InvokeAzureAgent yerine InvokeFunctionTool ile çağırın.");
    }
}

// Konuşmaların mesaj geçmişini ID'leriyle birlikte bellekte saklar.

using System.Collections.Concurrent;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse.Conversation;

public class ConversationStore
{
    private readonly ConcurrentDictionary<Guid, ChatMessage[]> _conversations = new();

    public Guid Create(ChatMessage systemMessage)
    {
        var id = Guid.NewGuid();
        _conversations[id] = [systemMessage];
        return id;
    }

    // Bir kopya döndürür; böylece başarısız bir model çağrısı kayıtlı geçmişte yarım bir tur bırakamaz.
    public List<ChatMessage>? Find(Guid id)
    {
        return _conversations.TryGetValue(id, out ChatMessage[]? history) ? [.. history] : null;
    }

    public void Save(Guid id, List<ChatMessage> history)
    {
        _conversations[id] = [.. history];
    }
}

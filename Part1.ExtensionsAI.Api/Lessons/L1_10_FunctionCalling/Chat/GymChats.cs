// Spor salonu sohbetlerinin geçmişini bellekte saklar.

using System.Collections.Concurrent;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Chat;

public static class GymChats
{
    private readonly static ConcurrentDictionary<string, ChatMessage[]> Chats = new();

    // Bir kopya döndürür. Yeni bir sohbet system mesajıyla başlar.
    public static List<ChatMessage> Load(string id)
    {
        return Chats.TryGetValue(id, out ChatMessage[]? history)
            ? [.. history]
            : [new ChatMessage(ChatRole.System, "Sen bir spor salonu asistanısın. En fazla iki kısa cümleyle cevap ver.")];
    }

    public static void Save(string id, List<ChatMessage> history)
    {
        Chats[id] = [.. history];
    }
}

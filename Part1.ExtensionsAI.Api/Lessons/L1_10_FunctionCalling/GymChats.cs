using System.Collections.Concurrent;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class GymChats
{
    private static readonly ConcurrentDictionary<string, ChatMessage[]> Chats = new();

    // Returns a copy. A new chat starts with the system message.
    public static List<ChatMessage> Load(string id)
    {
        return Chats.TryGetValue(id, out ChatMessage[]? history)
            ? [.. history]
            : [new ChatMessage(ChatRole.System, "You are a gym assistant. Answer in at most two short sentences.")];
    }

    public static void Save(string id, List<ChatMessage> history)
    {
        Chats[id] = [.. history];
    }
}

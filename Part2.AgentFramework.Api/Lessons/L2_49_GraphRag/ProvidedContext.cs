// Bir çalıştırmada context provider'ın modele eklediği mesajları okur.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_49_GraphRag;

internal static class ProvidedContext
{
    public static string[] Read(AIAgent agent, AgentSession session)
    {
        List<ChatMessage> history = agent.GetService<InMemoryChatHistoryProvider>()?.GetMessages(session) ?? [];

        // Framework, modele giden her mesajın nereden geldiğini işaretler. Burada yalnızca provider'dan gelenler alınır.
        return
        [
            .. history
                .Where(message => message.GetAgentRequestMessageSourceType() == AgentRequestMessageSourceType.AIContextProvider)
                .Select(message => message.Text)
        ];
    }
}

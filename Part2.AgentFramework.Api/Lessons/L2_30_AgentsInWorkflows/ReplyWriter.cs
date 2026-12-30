// 01, 03 ve 04 numaralı dosyaların ortak agent'ı: verilmiş bir kararı müşteriye açıklar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_30_AgentsInWorkflows;

public static class ReplyWriter
{
    public static AIAgent Create(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "ReplyWriter",
                instructions: """
                    Bir online mağazada iade taleplerini cevaplıyorsun.
                    Karar verildi. Kararı müşteriye iki kısa cümleyle açıkla.
                    """)
            .WithTelemetry();
    }
}

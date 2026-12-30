// Dersin agent'ı. Kendi uygulamanızda, durable extension'da ve Foundry'de aynı agent kodu çalışabilir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_01_ChoosingHosting;

internal static class TripAgent
{
    public static AIAgent Create(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "TripAgent",
                instructions: "Çalışanların iş gezilerini planlamasına yardım ediyorsun. En fazla iki kısa cümleyle cevap ver.")
            .WithTelemetry();
    }
}

// Dersin bütün endpoint'lerinin kullandığı tren yolculuğu agent'ını tanımlar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState;

internal static class TrainAgent
{
    // Agent konuşma tutmaz, bu yüzden her istek aynı ayarları kullanabilir.
    public static AIAgent Create(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "TrainHelper",
                instructions: "Tren yolcularına yardım et. Yalnızca yolcunun söylediği bilgileri kullan. "
                    + "Bir şeyi bilmiyorsan bunu söyle. Tek bir kısa cümleyle cevap ver.")
            .WithTelemetry();
    }
}

// Dersin üç agent'ını tanımlar: ilk karşılayan Triage ve iki uzman.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_35_Handoff;

// Kimin kime devredebileceğine her örnek kendisi karar verir.
internal sealed class SupportTeam(IChatClient chatClient)
{
    public AIAgent Triage { get; } = Create(
        chatClient,
        name: "Triage",
        description: "İlk karşılayan. Müşterinin neye ihtiyacı olduğunu anlar.",
        instructions: "Bir online mağazada müşteriyi ilk karşılayan sensin. Müşteriyi doğru uzmana devret. Müşterinin ne istediği açık değilse tek bir kısa soru sor.");

    public AIAgent Orders { get; } = Create(
        chatClient,
        name: "Orders",
        description: "Bir siparişin nerede olduğunu ve ne zaman geleceğini bilir.",
        instructions: "Teslimat sorularını cevaplıyorsun. Yalnızca tool'un döndürdüğü bilgileri kullan. Bir ya da iki kısa cümleyle cevap ver.",
        AIFunctionFactory.Create(Shop.TrackOrder));

    public AIAgent Refunds { get; } = Create(
        chatClient,
        name: "Refunds",
        description: "İadelere karar verir.",
        instructions: "İade isteklerini cevaplıyorsun. Yalnızca tool'un döndürdüğü bilgileri kullan. Bir ya da iki kısa cümleyle cevap ver.",
        AIFunctionFactory.Create(Shop.CheckRefund));

    private static AIAgent Create(IChatClient chatClient, string name, string description, string instructions, params AITool[] tools)
    {
        return chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                // Sabit bir ID. Bu olmazsa her yeni agent nesnesi rastgele bir ID alır ve kaydedilmiş konuşma artık uymaz.
                Id = name,
                Name = name,
                Description = description,
                ChatOptions = new ChatOptions { Instructions = instructions, Tools = tools }
            })
            .WithTelemetry();
    }
}

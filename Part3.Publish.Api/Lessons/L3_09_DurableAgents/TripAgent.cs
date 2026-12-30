// Dersin agent'ı. Model çağrılarını da sayar; böylece hangi adımların gerçekten yeniden çalıştığını görürsünüz.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

internal static class TripAgent
{
    public const string Name = "DurableTripAgent";

    private static int _modelCalls;

    // Yalnızca bu process için. Yeniden başlatmadan sonra sayaç sıfırdan başlar.
    public static int ModelCallsInThisProcess => Volatile.Read(ref _modelCalls);

    public static AIAgent Create(IChatClient chatClient)
    {
        IChatClient countingClient = chatClient.AsBuilder()
            .Use(async (messages, options, next, cancellationToken) =>
            {
                Interlocked.Increment(ref _modelCalls);
                await next(messages, options, cancellationToken);
            })
            .Build();

        return countingClient
            .AsAIAgent(
                name: Name,
                instructions: "Çalışanların iş gezilerini planlamasına yardım ediyorsun. En fazla iki kısa cümleyle cevap ver.")
            .WithTelemetry();
    }
}

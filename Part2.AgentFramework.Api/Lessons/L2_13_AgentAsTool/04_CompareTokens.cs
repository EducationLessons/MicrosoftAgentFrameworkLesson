// Aynı soruyu tool'un sahibi olan tek bir agent'a ve uzman kullanan bir agent'a sorar; token farkını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_13_AgentAsTool;

public static class CompareTokens
{
    private const string Instructions = "Toplantı planlamaya yardım et. Yalnızca tool'ların döndürdüğü bilgileri kullan. Kısa cevap ver.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-tokens", AskBothAsync);
    }

    private async static Task<TokenComparison> AskBothAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Metot doğrudan bu agent'ın tool'udur.
        AIAgent oneAgent = chatClient
            .AsAIAgent(name: "OneAgent", instructions: Instructions, tools: [AIFunctionFactory.Create(Specialists.FindFreeRooms)])
            .WithTelemetry();

        // Bu agent aynı metoda uzman üzerinden ulaşır.
        AIAgent mainAgent = chatClient
            .AsAIAgent(name: "MainAgent", instructions: Instructions, tools: [Specialists.CreateRoomAgent(chatClient).AsAIFunction()])
            .WithTelemetry();

        AgentResponse direct = await oneAgent.RunAsync(question, cancellationToken: cancellationToken);
        AgentResponse throughSpecialist = await mainAgent.RunAsync(question, cancellationToken: cancellationToken);

        // İkinci sayı uzmanın token'larını içermez. Toplamı görmek için trace'e bak.
        return new TokenComparison(RunResult.From(direct), RunResult.From(throughSpecialist));
    }
}

public record TokenComparison(RunResult OneAgent, RunResult MainAgent);

// Tool'un yazdığı bir değeri middleware sonraki çalıştırmalarda da okur: değer session'ın StateBag'inde durur.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.SharedState;

public static class DataInTheSession
{
    private const string LastParcelKey = "lastParcel";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/data-in-the-session", RunAsync);
    }

    private async static Task<SessionDataResult> RunAsync(string first, string second, IChatClient chatClient, CancellationToken cancellationToken)
    {
        List<string> log = [];

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ParcelHelper",
                instructions: "Kargo sorularını tek bir kısa cümleyle cevapla.",
                tools: [AIFunctionFactory.Create(GetParcelStatus)])
            .AsBuilder()
            .Use(async (messages, session, options, next, token) =>
            {
                // Çağıran bir session vermediyse burada null gelir.
                string before = session?.StateBag.GetValue<string>(LastParcelKey) ?? "yok";
                await next(messages, session, options, token);
                string after = session?.StateBag.GetValue<string>(LastParcelKey) ?? "yok";
                log.Add($"son kargo: önce {before}, sonra {after}");
            })
            .Build()
            .WithTelemetry();

        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        await agent.RunAsync(first, session, cancellationToken: cancellationToken);
        AgentResponse response = await agent.RunAsync(second, session, cancellationToken: cancellationToken);

        // Başka bir konuşmanın session'ı başkadır, bu yüzden değeri görmez.
        AgentSession otherSession = await agent.CreateSessionAsync(cancellationToken);
        await agent.RunAsync(second, otherSession, cancellationToken: cancellationToken);

        return new SessionDataResult(response.Text, [.. log]);
    }

    [Description("Bir kargonun güncel durumunu döndürür.")]
    private static string GetParcelStatus([Description("Takip numarası, örneğin P-1001")] string trackingNumber)
    {
        AIAgent.CurrentRunContext?.Session?.StateBag.SetValue(LastParcelKey, trackingNumber);
        return "Dağıtımda, bugün 14:00 ile 16:00 arasında teslim edilecek";
    }
}

public record SessionDataResult(string SecondAnswer, string[] MiddlewareLog);

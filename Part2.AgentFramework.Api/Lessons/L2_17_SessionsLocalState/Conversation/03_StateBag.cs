// Uygulamanın kendi değerini StateBag ile konuşmanın yanında saklar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.Conversation;

public static class StateBag
{
    private const string BookingCodeKey = "bookingCode";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/state-bag", KeepValueAsync);
    }

    private async static Task<StateBagResult> KeepValueAsync(string bookingCode, string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = TrainAgent.Create(chatClient);
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);

        // Kodunuz konuşmanın yanında bir değer saklar.
        session.StateBag.SetValue(BookingCodeKey, bookingCode);

        AgentResponse response = await agent.RunAsync(question, session, cancellationToken: cancellationToken);

        // Kodunuz değeri okuyabilir, ama hiçbir şey onu modele göndermedi.
        string? storedCode = session.StateBag.GetValue<string>(BookingCodeKey);

        // İkinci kayıt, framework'ün çalıştırma sırasında eklediği sohbet geçmişidir.
        return new StateBagResult(storedCode, session.StateBag.Count, response.Text);
    }
}

public record StateBagResult(string? StoredCode, int Entries, string Answer);

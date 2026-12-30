// Döngü: açık todo kalmayana ya da kesin sınıra ulaşılana kadar agent'ı yeniden çalıştırır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

// Döngü deneyseldir; bu satır olmadan derleme MAAI001 hatasıyla durur.
#pragma warning disable MAAI001

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

public static class LoopUntilDone
{
    private const string LoopName = "loop";

    // Döngü, sonraki her çalıştırmadan önce bu metni gönderir ve açık maddeleri içine yazar.
    private const string Feedback =
        "Şu todo maddeleri hâlâ açık:\n" + TodoCompletionLoopEvaluator.RemainingTodosPlaceholder
        + "\nBunları bitir ve tamamlandı olarak işaretle. Sonra son cevabın tamamını yeniden yaz.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/loop-until-done", RunAsync);
    }

    private async static Task<IResult> RunAsync(string task, int maxRuns, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Sınırı çağıran seçer, ama en fazla ne olabileceğine kodunuz karar verir.
        if (maxRuns is < 1 or > 6)
        {
            return Results.Problem("'maxRuns' 1 ile 6 arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        var counter = new CountingChatClient(chatClient);

        HarnessAgentOptions options = EventAgent.CreateOptions("execute");

        // Her çalıştırmayı kısa tutar: bir tur tool çağrısı, sonra tool'suz son bir çağrı.
        options.MaximumIterationsPerRequest = 1;

        // Bitiş koşulu: açık todo kalmaması. Kesin sınır: maddeler açık kalsa bile maxRuns.
        options.LoopEvaluators = [new TodoCompletionLoopEvaluator(new TodoCompletionLoopEvaluatorOptions { FeedbackMessageTemplate = Feedback })];
        options.LoopAgentOptions = new LoopAgentOptions { MaxIterations = maxRuns, OnBehalfOfAuthorName = LoopName };

        AIAgent agent = counter.AsHarnessAgent(options).WithTelemetry();
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(task, session, cancellationToken: cancellationToken);

        Todo[] todos = await EventAgent.GetTodosAsync(agent, session, cancellationToken);

        // Döngü, sonraki her çalıştırmayı kendi mesajıyla başlatır; bu mesajlar çalıştırma sayısını verir.
        int runs = 1 + response.Messages.Count(message => message.AuthorName == LoopName);

        // Hiç liste yazmayan bir agent'ın da açık maddesi yoktur, bu yüzden boş listeyi de kontrol edin.
        bool finished = todos.Length > 0 && todos.All(todo => todo.Done);

        return Results.Ok(new LoopResult(finished, runs, response.Messages[^1].Text, todos, counter.Cost));
    }
}

public record LoopResult(bool Finished, int Runs, string Answer, Todo[] Todos, Cost Cost);

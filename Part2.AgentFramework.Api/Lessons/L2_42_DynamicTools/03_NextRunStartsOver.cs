// Aynı session'da iki soru sorar: yüklenen tool'lar yalnızca o çalıştırmada kalır, sonraki çalıştırma yine tek tool ile başlar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_42_DynamicTools;

public static class NextRunStartsOver
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/next-run-starts-over", AskTwiceAsync);
    }

    private async static Task<NextRunStartsOverResponse> AskTwiceAsync(string question, string followUp, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var log = new ModelCallLog();

        AIAgent agent = log.Wrap(chatClient)
            .AsAIAgent(
                name: "StoreAssistant",
                instructions: """
                    Bir internet mağazasının müşterilerine yardım et. Bir ya da iki kısa cümleyle cevap ver. Yalnızca tool'ların döndürdüğü bilgileri kullan.
                    Tek bir tool ile başlarsın. Bir soru elinde olmayan bir tool gerektirdiğinde önce LoadTools'u çağır. Tool gerektirmeyen sorularda hiçbir grup yükleme.
                    """,
                tools: [ToolLoader.Tool])
            .WithTelemetry();

        // İki soru da aynı session'da sorulur, yani ikinci çalıştırma ilk konuşmayı görür.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);

        AgentResponse first = await agent.RunAsync(question, session, cancellationToken: cancellationToken);
        int firstRunCalls = log.Calls.Count;

        // Agent her çalıştırmada kendi tool listesinin yeni bir kopyasıyla başlar. İlk çalıştırmada yüklenenler burada yoktur.
        AgentResponse second = await agent.RunAsync(followUp, session, cancellationToken: cancellationToken);

        return new NextRunStartsOverResponse(
            new RunCalls(first.Text, [.. log.Calls.Take(firstRunCalls)]),
            new RunCalls(second.Text, [.. log.Calls.Skip(firstRunCalls)]));
    }
}

public record NextRunStartsOverResponse(RunCalls FirstRun, RunCalls SecondRun);

public record RunCalls(string Answer, ModelCall[] ModelCalls);

// Ana agent her şehir için arka planda bir araştırmacı başlatır; hepsi aynı anda çalışır, sonra sonuçlar toplanır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

// Background agent'lar deneyseldir; bu satır olmadan derleme MAAI001 hatasıyla durur.
#pragma warning disable MAAI001

namespace Part2.AgentFramework.Api.Lessons.L2_44_BackgroundAgents;

public static class InTheBackground
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/in-the-background", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        var archive = new CityArchive();

        // Provider, ana agent'a görev başlatma, bekleme ve sonuç alma tool'larını verir.
        var backgroundAgents = new BackgroundAgentsProvider([archive.CreateResearcher(chatClient)]);

        AIAgent travelPlanner = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "TravelPlanner",
                ChatOptions = new ChatOptions
                {
                    Instructions = "Sorudaki her şehir için CityResearcher üzerinde ayrı bir background task başlat. "
                        + "Beklemeden önce bütün task'ları başlat. Sonra hepsinin bitmesini bekle ve sonuçlarını al. "
                        + "Yalnızca bu sonuçları kullan. Sonunda şehirleri kısaca karşılaştır ve birini öner."
                },
                AIContextProviders = [backgroundAgents]
            })
            .WithTelemetry();

        // Task'lar session'a bağlıdır: başlatan da, sonucu alan da aynı session olmalıdır.
        AgentSession session = await travelPlanner.CreateSessionAsync(cancellationToken);

        try
        {
            AgentResponse response = await travelPlanner.RunAsync(question, session, cancellationToken: cancellationToken);

            return Results.Ok(ResearchResult.From(response, archive));
        }
        finally
        {
            // İstek bitse de task'lar çalışmaya devam eder. Bu çağrı, hâlâ çalışanları iptal eder.
            await backgroundAgents.ReleaseSessionAsync(session, cancellationToken: CancellationToken.None);
        }
    }
}

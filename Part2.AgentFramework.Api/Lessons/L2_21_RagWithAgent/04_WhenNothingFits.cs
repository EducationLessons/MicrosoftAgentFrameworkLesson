// Hiçbir belge soruyu cevaplamadığında agent'ın "bilmiyorum" demesini sağlar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_21_RagWithAgent;

public static class WhenNothingFits
{
    private const string Role = "Bir kamp alanının misafirlerinin sorularını cevaplıyorsun. Bir ya da iki kısa cümle kullan.";

    private const string Rules =
        """
        Yalnızca bu konuşmadaki kaynak belgelerde yazan bilgileri kullan. Tahmin yürütme ve genel bilgi kullanma.
        Kaynak belge yoksa ya da belgeler cevabı içermiyorsa bilmediğini söyle ve misafiri resepsiyona yönlendir.
        """;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/when-nothing-fits", AskTwiceAsync);
    }

    private async static Task<WhenNothingFitsResponse> AskTwiceAsync(string question, CampsiteSearch search, IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        // Aynı soru ve aynı arama. Yalnızca talimatlar farklı.
        AgentResponse withoutRules = await CreateAgent(Role).RunAsync(question, cancellationToken: cancellationToken);
        AgentResponse withRules = await CreateAgent($"{Role}\n{Rules}").RunAsync(question, cancellationToken: cancellationToken);

        // Yalnızca aramanın sonucunu göstermek için. Provider aynı aramayı her çalıştırmada zaten yaptı.
        IEnumerable<TextSearchProvider.TextSearchResult> found = await search.SearchAsync(question, cancellationToken);

        return new WhenNothingFitsResponse([.. found.Select(document => document.SourceName)], withoutRules.Text, withRules.Text);

        AIAgent CreateAgent(string instructions)
        {
            return chatClient
                .AsAIAgent(new ChatClientAgentOptions
                {
                    Name = "CampsiteAssistant",
                    ChatOptions = new ChatOptions { Instructions = instructions },
                    AIContextProviders = [new TextSearchProvider(search.SearchAsync, loggerFactory: loggerFactory)]
                })
                .WithTelemetry();
        }
    }
}

public record WhenNothingFitsResponse(string?[] FoundDocuments, string WithoutRules, string WithRules);

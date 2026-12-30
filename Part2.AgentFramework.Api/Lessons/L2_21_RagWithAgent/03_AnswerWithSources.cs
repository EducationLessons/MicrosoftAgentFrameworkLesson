// Cevabı, dayandığı belgelerin adları ve bağlantılarıyla birlikte döndürür.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_21_RagWithAgent;

public static class AnswerWithSources
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/answer-with-sources", AskAsync);
    }

    private async static Task<AnswerWithSourcesResponse> AskAsync(string question, CampsiteSearch search, IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        // Bu istekte bulunanları sakla. Provider her istekte yeniden oluşturulur, bu yüzden istekler listeyi paylaşmaz.
        List<TextSearchProvider.TextSearchResult> found = [];

        var provider = new TextSearchProvider(
            async (query, searchCancellationToken) =>
            {
                found = [.. await search.SearchAsync(query, searchCancellationToken)];
                return found;
            },
            // Modelden kaynakları cevabın içine yazmasını isteyen varsayılan metnin yerine geçer.
            new TextSearchProviderOptions { CitationsPrompt = "Cevap metninde belgelerden söz etme. Belgelerin adlarını ayrı döndür." },
            loggerFactory);

        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "CampsiteAssistant",
                ChatOptions = new ChatOptions { Instructions = "Bir kamp alanının misafirlerinin sorularını cevaplıyorsun. Bir ya da iki kısa cümle kullan." },
                AIContextProviders = [provider]
            })
            .WithTelemetry();

        AgentResponse<SourcedAnswer> response = await agent.RunAsync<SourcedAnswer>(question, cancellationToken: cancellationToken);
        SourcedAnswer answer = response.Result;

        // Adları ve bağlantıları kendi belgelerimizden al. Aramanın bulmadığı bir ad atılır.
        IEnumerable<Source> sources = found
            .Where(document => answer.UsedDocuments.Contains(document.SourceName))
            .Select(document => new Source(document.SourceName, document.SourceLink));

        return new AnswerWithSourcesResponse(answer.Answer, [.. sources]);
    }
}

public record SourcedAnswer(
    string Answer,
    [property: Description("Cevabın dayandığı her belgenin SourceDocName değeri, birebir. Hiçbiri kullanılmadıysa boş.")] string[] UsedDocuments);

public record AnswerWithSourcesResponse(string Answer, Source[] Sources);

public record Source(string? Name, string? Link);

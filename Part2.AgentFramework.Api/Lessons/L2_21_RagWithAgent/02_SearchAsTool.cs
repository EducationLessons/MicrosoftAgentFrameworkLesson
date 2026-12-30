// Aramayı tool olarak sunar: ne zaman ve hangi metinle arama yapılacağına model karar verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_21_RagWithAgent;

public static class SearchAsTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-as-tool", AskAsync);
    }

    private async static Task<SearchAsToolResponse> AskAsync(string message, CampsiteSearch search, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Provider artık arama sonuçlarını değil, bir tool ekler. Açıklama, modele onu ne zaman kullanacağını söyler.
        var options = new TextSearchProviderOptions
        {
            SearchTime = TextSearchProviderOptions.TextSearchBehavior.OnDemandFunctionCalling,
            FunctionToolName = "search_campsite_documents",
            FunctionToolDescription = "Kamp alanının kurallarında ve fiyatlarında arama yapar. Kamp alanıyla ilgili her soruda kullan."
        };

        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "CampsiteAssistant",
                ChatOptions = new ChatOptions { Instructions = "Bir kamp alanının misafirleriyle konuşuyorsun. Bir ya da iki kısa cümle kullan." },
                AIContextProviders = [new TextSearchProvider(search.SearchAsync, options)]
            })
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(message, cancellationToken: cancellationToken);

        // Arama metnini model kendisi yazar. Cevaptaki tool çağrıları, modelin ne aradığını gösterir.
        IEnumerable<string?> searches = response.Messages
            .SelectMany(responseMessage => responseMessage.Contents)
            .OfType<FunctionCallContent>()
            .Select(call => call.Arguments?["userQuestion"]?.ToString());

        return new SearchAsToolResponse(response.Text, [.. searches]);
    }
}

public record SearchAsToolResponse(string Answer, string?[] Searches);

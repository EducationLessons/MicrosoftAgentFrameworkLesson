// Her çalıştırmadan önce belgelerde arama yapan ve bulduklarını modele ekleyen bir agent gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_21_RagWithAgent;

public static class SearchBeforeEveryRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-before-every-run", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, CampsiteSearch search, IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Provider her çalıştırmadan önce kullanıcının mesajıyla arama yapar ve sonuçları ek bir mesaj olarak ekler.
        // Arama hata verirse agent yine cevap verir, ama belgeler olmadan. Hatayı yalnızca log gösterir.
        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "CampsiteAssistant",
                ChatOptions = new ChatOptions { Instructions = "Bir kamp alanının misafirlerinin sorularını cevaplıyorsun. Bir ya da iki kısa cümle kullan." },
                AIContextProviders = [new TextSearchProvider(search.SearchAsync, loggerFactory: loggerFactory)]
            })
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
        return Results.Ok(new SearchBeforeEveryRunResponse(response.Text));
    }
}

public record SearchBeforeEveryRunResponse(string Answer);

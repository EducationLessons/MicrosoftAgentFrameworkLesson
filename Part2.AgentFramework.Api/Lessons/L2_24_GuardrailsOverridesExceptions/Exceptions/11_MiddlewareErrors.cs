// Middleware'in kendi hatasını hata yakalayıcının ancak en dıştaysa yakaladığını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Exceptions;

public static class MiddlewareErrors
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/middleware-errors", CompareAsync);
    }

    private async static Task<MiddlewareErrorsResponse> CompareAsync(SafeAnswer safeAnswer, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // İlk Use en dıştaki katmandır.
        AIAgent handlerFirst = ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: safeAnswer.RunAsync, runStreamingFunc: safeAnswer.RunStreamingAsync)
            .Use(runFunc: CheckQuotaAsync, runStreamingFunc: null)
            .Build()
            .WithTelemetry();

        // Yanlış: kota kontrolü dışarıda kalır, bu yüzden exception'ı yakalayıcıdan hiç geçmez.
        AIAgent handlerLast = ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: CheckQuotaAsync, runStreamingFunc: null)
            .Use(runFunc: safeAnswer.RunAsync, runStreamingFunc: safeAnswer.RunStreamingAsync)
            .Build()
            .WithTelemetry();

        return new MiddlewareErrorsResponse(
            await DescribeAsync(handlerFirst, cancellationToken),
            await DescribeAsync(handlerLast, cancellationToken));
    }

    // Kendisi hata veren bir middleware. Model çağrılmadan önce hata verir.
    private static Task<AgentResponse> CheckQuotaAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Kota servisi cevap vermedi.");
    }

    // Yalnızca ders için: gerçek bir endpoint, exception'ın adını döndürmez.
    private async static Task<string> DescribeAsync(AIAgent agent, CancellationToken cancellationToken)
    {
        try
        {
            AgentResponse response = await agent.RunAsync("P-204 kodlu kargo nerede?", cancellationToken: cancellationToken);
            return $"Cevap: {response.Text}";
        }
        catch (InvalidOperationException exception)
        {
            return $"Çağırana {exception.GetType().Name} ulaştı";
        }
    }
}

public record MiddlewareErrorsResponse(string HandlerFirst, string HandlerLast);

// Model çağrısı hata verdiğinde hazır bir cevap döndürür; hem normal hem streaming çağrılarda.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Exceptions;

public static class ModelErrors
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/model-errors", AskAsync);
        lesson.MapGet("/model-errors-streaming", StreamAsync);
    }

    private async static Task<ModelErrorsResponse> AskAsync(string question, SafeAnswer safeAnswer, OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        AIAgent agent = CreateAgent(openRouterClient, safeAnswer);
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new ModelErrorsResponse(response.Text, Failed: response.FinishReason == SafeAnswer.Failed);
    }

    private static IResult StreamAsync(string question, SafeAnswer safeAnswer, OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        AIAgent agent = CreateAgent(openRouterClient, safeAnswer);

        return Results.ServerSentEvents(agent
            .RunStreamingAsync(question, cancellationToken: cancellationToken)
            .Select(update => new ModelErrorsResponse(update.Text, Failed: update.FinishReason == SafeAnswer.Failed)));
    }

    private static AIAgent CreateAgent(OpenAIClient openRouterClient, SafeAnswer safeAnswer)
    {
        // Böyle bir model yok, bu yüzden OpenRouter her çağrıyı reddeder.
        IChatClient brokenClient = openRouterClient.GetChatClient("openai/no-such-model").AsIChatClient();

        return ParcelAgent.Create(brokenClient)
            .AsBuilder()
            .Use(runFunc: safeAnswer.RunAsync, runStreamingFunc: safeAnswer.RunStreamingAsync)
            .Build()
            .WithTelemetry();
    }
}

public record ModelErrorsResponse(string Answer, bool Failed);

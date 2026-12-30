// Aynı middleware'in, tool döngüsünün üstünde bir kez, altında ise her model çağrısında çalıştığını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.ChatLayer;

public static class AroundTheToolLoop
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/around-the-tool-loop", AskAsync);
    }

    private async static Task<AroundTheToolLoopResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        int above = 0;
        int below = 0;

        // İlk eklenen katman en dıştadır.
        IChatClient countingClient = chatClient.AsBuilder()
            .Use(async (messages, options, next, token) =>
            {
                above++;
                await next(messages, options, token);
            })
            // Tool döngüsü. Pipeline'da zaten bulunduğu için agent ikincisini eklemez.
            .UseFunctionInvocation()
            .Use(async (messages, options, next, token) =>
            {
                below++;
                await next(messages, options, token);
            })
            .Build();

        AIAgent agent = CinemaAgent.Create(countingClient).WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new AroundTheToolLoopResponse(response.Text, above, below);
    }
}

public record AroundTheToolLoopResponse(string Answer, int CallsAboveToolLoop, int CallsBelowToolLoop);

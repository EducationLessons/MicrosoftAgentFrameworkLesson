// Tek bir çalıştırmada üç middleware katmanının hangi sırayla çalıştığını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.Layers;

public static class ThreeLayers
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/three-layers", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        var steps = new List<string>();

        // Chat client katmanı: her model çağrısını sarar. Agent'tan önce, chat client'a eklenir.
        IChatClient clientWithSteps = chatClient.AsBuilder()
            .Use(async (messages, options, next, token) =>
            {
                steps.Add("model çağrısı başladı");
                await next(messages, options, token);
                steps.Add("model çağrısı bitti");
            })
            .Build();

        AIAgent agent = CinemaAgent.Create(clientWithSteps).AsBuilder()
            // Agent run katmanı: çalıştırmanın tamamını sarar.
            .Use(async (messages, session, options, next, token) =>
            {
                steps.Add("çalıştırma başladı");
                await next(messages, session, options, token);
                steps.Add("çalıştırma bitti");
            })
            // Function call katmanı: her tool çağrısını sarar.
            .Use(async (_, context, next, token) =>
            {
                steps.Add($"{context.Function.Name} başladı");
                object? result = await next(context, token);
                steps.Add($"{context.Function.Name} bitti");
                return result;
            })
            .Build()
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new ThreeLayersResponse(response.Text, steps));
    }
}

public record ThreeLayersResponse(string Answer, IReadOnlyList<string> Steps);

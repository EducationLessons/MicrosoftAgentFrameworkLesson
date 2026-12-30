// Tool çağrılarını saran function middleware'de sıranın ters olduğunu gösterir: agent'ınki dışta kalır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.Scope;

public static class FunctionMiddlewareOrder
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/function-middleware-order", RunAsync);
    }

    private async static Task<FunctionOrderResult> RunAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        List<string> steps = [];

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ParcelHelper",
                instructions: "Kargo sorularını tek bir kısa cümleyle cevapla.",
                tools: [AIFunctionFactory.Create(ParcelTool.GetParcelStatus)])
            .AsBuilder()
            .Use(async (_, context, next, token) =>
            {
                steps.Add("audit (agent): tool'dan önce");
                object? result = await next(context, token);
                steps.Add("audit (agent): tool'dan sonra");
                return result;
            })
            .Build()
            .WithTelemetry();

        await agent
            .AsBuilder()
            .Use(async (_, context, next, token) =>
            {
                steps.Add("debug (çalıştırma): tool'dan önce");
                object? result = await next(context, token);
                steps.Add("debug (çalıştırma): tool'dan sonra");
                return result;
            })
            .Build()
            .RunAsync(question, cancellationToken: cancellationToken);

        return new FunctionOrderResult([.. steps]);
    }
}

public record FunctionOrderResult(string[] Steps);

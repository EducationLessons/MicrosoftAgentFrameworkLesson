// Yalnızca bir çalıştırmanın model çağrılarını sarar: run options içindeki ChatClientFactory.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.Scope;

public static class ChatClientForOneRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/chat-client-for-one-run", RunTwiceAsync);
    }

    private async static Task<ChatClientScopeResult> RunTwiceAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        List<string> steps = [];

        // Agent kapsamı: agent bu client ile oluşturulur, bu yüzden her çalıştırma onu kullanır.
        AIAgent agent = AddSteps(chatClient, "agent client", steps)
            .AsAIAgent(
                name: "ParcelHelper",
                instructions: "Kargo sorularını tek bir kısa cümleyle cevapla.",
                tools: [AIFunctionFactory.Create(ParcelTool.GetParcelStatus)])
            .WithTelemetry();

        await agent.RunAsync(question, cancellationToken: cancellationToken);
        string[] firstRun = [.. steps];
        steps.Clear();

        // Çalıştırma kapsamı: factory, agent'ın client'ını alır ve yalnızca bu çalıştırma için sarar.
        var options = new ChatClientAgentRunOptions
        {
            ChatClientFactory = agentClient => AddSteps(agentClient, "çalıştırma client'ı", steps)
        };
        await agent.RunAsync(question, options: options, cancellationToken: cancellationToken);

        return new ChatClientScopeResult(firstRun, [.. steps]);
    }

    private static IChatClient AddSteps(IChatClient innerClient, string name, List<string> steps)
    {
        return innerClient
            .AsBuilder()
            .Use(async (messages, options, next, token) =>
            {
                steps.Add($"{name}: önce");
                await next(messages, options, token);
                steps.Add($"{name}: sonra");
            })
            .Build();
    }
}

public record ChatClientScopeResult(string[] FirstRun, string[] SecondRunWithFactory);

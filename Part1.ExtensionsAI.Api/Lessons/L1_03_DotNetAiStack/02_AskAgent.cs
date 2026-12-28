using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_03_DotNetAiStack;

public static class AskAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-agent", AskAsync);
    }

    private static async Task<AgentAnswer> AskAsync(string question, IChatClient chatClient, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        // The agent is built on top of the same IChatClient and carries its own instructions.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "HelpDesk",
                instructions: "You are an IT help desk assistant. Answer in at most three short sentences.")
            .AsBuilder()
            .UseOpenTelemetry(sourceName: environment.ApplicationName)
            .Build();

        // Only the question is sent. The agent adds its instructions.
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new AgentAnswer(response.Text, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount);
    }
}

public record AgentAnswer(string Answer, long? InputTokens, long? OutputTokens);

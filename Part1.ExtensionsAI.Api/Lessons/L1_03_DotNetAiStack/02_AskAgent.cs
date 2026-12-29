// Aynı soruyu, IChatClient üzerine kurulan ve kendi talimatlarını taşıyan bir Agent Framework agent'ına sorar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_03_DotNetAiStack;

public static class AskAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-agent", AskAsync);
    }

    private async static Task<AgentAnswer> AskAsync(string question, IChatClient chatClient, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        // Agent aynı IChatClient üzerine kurulur ve kendi talimatlarını taşır.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "HelpDesk",
                instructions: "Sen bir BT yardım masası asistanısın. En fazla üç kısa cümleyle cevap ver.")
            .AsBuilder()
            .UseOpenTelemetry(sourceName: environment.ApplicationName)
            .Build();

        // Yalnızca soru gönderilir. Agent kendi talimatlarını ekler.
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new AgentAnswer(response.Text, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount);
    }
}

public record AgentAnswer(string Answer, long? InputTokens, long? OutputTokens);

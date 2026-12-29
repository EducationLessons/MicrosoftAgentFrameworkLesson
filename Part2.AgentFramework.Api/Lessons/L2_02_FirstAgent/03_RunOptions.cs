// Agent'ı değiştirmeden, yalnızca tek bir çalıştırma için geçerli seçenekler verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_02_FirstAgent;

public static class RunOptions
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/run-options", RunWithOptionsAsync);
    }

    private async static Task<RunOptionsResponse> RunWithOptionsAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "Kullanıcının görevini en fazla beş kısa, numaralı adıma böl. Yalnızca adımları döndür.")
            .WithTelemetry();

        // Bu seçenekler tek çalıştırma için geçerlidir. Talimatlar, agent'ın kendi talimatlarına eklenir.
        var options = new ChatClientAgentRunOptions(new ChatOptions
        {
            Instructions = "Adımları İspanyolca yaz."
        });

        AgentResponse spanish = await agent.RunAsync(task, options: options, cancellationToken: cancellationToken);

        // Sonraki çalıştırmada seçenek yoktur, bu yüzden agent önceki gibi çalışır.
        AgentResponse normal = await agent.RunAsync(task, cancellationToken: cancellationToken);

        return new RunOptionsResponse(spanish.Text, normal.Text);
    }
}

public record RunOptionsResponse(string WithOptions, string WithoutOptions);

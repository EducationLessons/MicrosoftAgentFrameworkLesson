// Cevabın biçimi YAML dosyasındaki outputSchema'dan gelir. Kodda cevap için bir C# türü yoktur.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_46_DeclarativeAgents;

public static class OutputSchema
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/output-schema", RunAsync);
    }

    private async static Task<IResult> RunAsync(
        string message, IChatClient chatClient, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        string yaml = await AgentFiles.ReadAsync(environment, "message-classifier.yaml", cancellationToken);

        var factory = new ChatClientPromptAgentFactory(chatClient);
        AIAgent agent = (await factory.CreateFromYamlAsync(yaml, cancellationToken)).WithTelemetry();

        AgentResponse response = await agent.RunAsync(message, cancellationToken: cancellationToken);

        // Text zaten dosyadaki şemaya uyan bir JSON'dur, bu yüzden olduğu gibi döner.
        return Results.Text(response.Text, "application/json");
    }
}

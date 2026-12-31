// Agent'ı bir YAML dosyasından oluşturur. Ad, talimatlar ve model ayarları dosyadadır, C# kodunda değildir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_46_DeclarativeAgents;

public static class LoadFromYaml
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/load-from-yaml", RunAsync);
    }

    private async static Task<IResult> RunAsync(
        string? question, IChatClient chatClient, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        string yaml = await AgentFiles.ReadAsync(environment, "hotel-assistant.yaml", cancellationToken);

        // Factory chat client'ı koddan alır. YAML dosyası bir sağlayıcı ya da bağlantı bilmez.
        var factory = new ChatClientPromptAgentFactory(chatClient);

        // YAML metni normal bir AIAgent'a dönüşür. Bu satır modeli çağırmaz.
        AIAgent agent = (await factory.CreateFromYamlAsync(yaml, cancellationToken)).WithTelemetry();

        // Buradan sonrası, kodla oluşturulmuş bir agent ile aynıdır.
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new LoadFromYamlResponse(agent.Name, agent.Description, response.Text));
    }
}

public record LoadFromYamlResponse(string? AgentName, string? Description, string Answer);

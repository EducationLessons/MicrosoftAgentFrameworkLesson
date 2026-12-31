// Aynı kod, istekte seçilen YAML dosyasıyla çalışır. Davranışı kod değil, dosya değiştirir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_46_DeclarativeAgents;

public static class SwapDefinition
{
    // İstek yalnızca bu dosyaları seçebilir. Böylece kullanıcı diskteki başka bir dosyayı okutamaz.
    private readonly static string[] Files = ["hotel-assistant.yaml", "hotel-assistant-detailed.yaml"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/swap-definition", RunAsync);
    }

    private async static Task<IResult> RunAsync(
        string question, string file, IChatClient chatClient, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        if (!Files.Contains(file))
        {
            return Results.Problem($"'{file}' bilinmiyor. Şunlardan birini seçin: {string.Join(", ", Files)}.", statusCode: StatusCodes.Status404NotFound);
        }

        string yaml = await AgentFiles.ReadAsync(environment, file, cancellationToken);

        var factory = new ChatClientPromptAgentFactory(chatClient);
        AIAgent agent = (await factory.CreateFromYamlAsync(yaml, cancellationToken)).WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Dosyadaki "model.id" yoksa agent, chat client'ın kendi modelini kullanır.
        string? model = (response.RawRepresentation as ChatResponse)?.ModelId;

        return Results.Ok(new SwapDefinitionResponse(file, agent.Name, model, response.Text));
    }
}

public record SwapDefinitionResponse(string File, string? AgentName, string? Model, string Answer);

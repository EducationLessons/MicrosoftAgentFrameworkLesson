// Gönderilen YAML metninden agent oluşturmayı dener. Hatalı bir tanım burada, model çağrılmadan ortaya çıkar.

using Microsoft.Agents.AI;
using Microsoft.Agents.ObjectModel;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_46_DeclarativeAgents;

public static class CheckDefinition
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/check-definition", CheckAsync);
    }

    private async static Task<IResult> CheckAsync(HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(request.Body);
        string yaml = await reader.ReadToEndAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(yaml))
        {
            return Results.Problem("İsteğin gövdesi bir YAML tanımı içermelidir.", statusCode: StatusCodes.Status400BadRequest);
        }

        try
        {
            var factory = new ChatClientPromptAgentFactory(chatClient);
            AIAgent agent = await factory.CreateFromYamlAsync(yaml, cancellationToken);

            // Agent oluştu. Factory'nin dosyadan ne okuduğunu görmek için alanları döndürür.
            string? instructions = agent.GetService<ChatClientAgent>()?.Instructions;
            ChatOptions? options = agent.GetService<ChatOptions>();
            string[] tools = [.. options?.Tools?.Select(tool => tool.Name) ?? []];

            return Results.Ok(new CheckedDefinition(agent.Name, instructions, options?.Temperature, tools));
        }
        catch (Exception exception) when (exception is YamlReaderException or InvalidDataException or NotSupportedException)
        {
            // YamlReaderException: metin geçerli bir YAML değil. InvalidDataException: "kind: Prompt" yok.
            // NotSupportedException: bilinmeyen bir tool türü var.
            return Results.Problem(exception.Message, statusCode: StatusCodes.Status400BadRequest, title: exception.GetType().Name);
        }
    }
}

public record CheckedDefinition(string? Name, string? Instructions, float? Temperature, IReadOnlyList<string> Tools);

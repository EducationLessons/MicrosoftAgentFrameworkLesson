// YAML dosyası bir function tool'un adını verir, C# kodu da o addaki fonksiyonu sağlar.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_46_DeclarativeAgents;

public static class FunctionTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/function-tool", RunAsync);
    }

    private async static Task<FunctionToolResponse> RunAsync(
        string question, IChatClient chatClient, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        string yaml = await AgentFiles.ReadAsync(environment, "price-assistant.yaml", cancellationToken);

        // Factory, dosyadaki tool adını bu listedeki fonksiyonun adıyla eşleştirir.
        var factory = new ChatClientPromptAgentFactory(chatClient, [AIFunctionFactory.Create(GetRoomPrice)]);
        AIAgent agent = (await factory.CreateFromYamlAsync(yaml, cancellationToken)).WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        string[] calledTools =
        [
            .. response.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>().Select(call => call.Name)
        ];

        return new FunctionToolResponse(response.Text, calledTools);
    }

    [Description("Bir oda tipinin gecelik fiyatını Türk lirası olarak döndürür; oda tipi yoksa null döndürür.")]
    private static int? GetRoomPrice([Description("Oda tipi: tek, çift ya da aile")] string roomType) => roomType switch
    {
        "tek" => 2400,
        "çift" => 3600,
        "aile" => 5200,
        _ => null
    };
}

public record FunctionToolResponse(string Answer, IReadOnlyList<string> CalledTools);

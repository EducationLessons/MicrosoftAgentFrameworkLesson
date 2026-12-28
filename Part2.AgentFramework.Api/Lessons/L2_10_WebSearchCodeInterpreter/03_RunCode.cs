// Modelin yazdığı Python kodunu sağlayıcıda çalıştırır ve kodu gösterir.

using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_10_WebSearchCodeInterpreter;

public static class RunCode
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/run-code", AskAsync);
    }

    private async static Task<RunCodeResponse> AskAsync(
        string question, [FromKeyedServices(ResponsesChatClient.Key)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Model Python yazar, sağlayıcı da onu bir container içinde çalıştırır. Bu API'de hiçbir şey çalışmaz.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "Calculator",
                instructions: "Her zaman Python koduyla hesapla. Tek bir kısa cümleyle cevap ver.",
                tools: [new HostedCodeInterpreterTool()])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Her çağrı, kodu byte olarak tutar. Boş liste, modelin hiç kod çalıştırmadığı anlamına gelir.
        string[] code =
        [
            .. response.Messages
                .SelectMany(message => message.Contents)
                .OfType<CodeInterpreterToolCallContent>()
                .SelectMany(call => call.Inputs ?? [])
                .OfType<DataContent>()
                .Select(input => Encoding.UTF8.GetString(input.Data.Span))
        ];

        return new RunCodeResponse(response.Text, code);
    }
}

public record RunCodeResponse(string Answer, IReadOnlyList<string> Code);

// Bir tool çalıştıktan sonra tool döngüsünü bitirir ve cevabın içinde ne kaldığını gösterir.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Guardrails;

public static class StopToolLoop
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stop-tool-loop", AskAsync);
    }

    private async static Task<StopToolLoopResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ParcelHelper",
                instructions: "Müşterilere kargoları konusunda yardım et. Müşterinin bir şikâyeti varsa hemen HandOver tool'unu çağır. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(ParcelAgent.GetParcel), AIFunctionFactory.Create(HandOver)])
            .AsBuilder()
            .Use(async (_, context, next, token) =>
            {
                object? result = await next(context, token);

                // Artık bir insan devralıyor. Sonuç modele geri gönderilmez.
                if (context.Function.Name == nameof(HandOver))
                {
                    context.Terminate = true;
                }

                return result;
            })
            .Build()
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Terminate sonrasında son mesaj bir cevap değil, bir tool sonucudur.
        FunctionResultContent? lastResult = response.Messages[^1].Contents.OfType<FunctionResultContent>().LastOrDefault();
        string answer = lastResult is null ? response.Text : $"Bir çalışanımız devralıyor. Kayıt numaranız: {lastResult.Result}.";

        return new StopToolLoopResponse(answer, response.Text, [.. response.Messages.Select(Describe)]);
    }

    [Description("Bir kargo hakkındaki şikâyeti bir insana devreder ve kayıt numarasını döndürür.")]
    private static string HandOver([Description("Kargo kodu")] string code) => $"CASE-{code}";

    // Rolü ve içerik türlerini yazar, örneğin "tool: FunctionResultContent".
    private static string Describe(ChatMessage message)
    {
        return $"{message.Role}: {string.Join(", ", message.Contents.Select(content => content.GetType().Name))}";
    }
}

public record StopToolLoopResponse(string Answer, string ResponseText, string[] Messages);

// Cevabı, çağırana dönmeden önce kontrol eder ve kurye telefonu içeriyorsa geri tutar.

using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Guardrails;

public static partial class CheckAnswer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/check-answer", AskAsync);
    }

    private async static Task<CheckAnswerResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Burada null doğrudur: streaming çağrısı cevabın tamamını bekler, böylece kontrol edilmemiş metin dışarı çıkmaz.
        AIAgent agent = ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: CheckOutputAsync, runStreamingFunc: null)
            .Build()
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new CheckAnswerResponse(
            response.Text,
            Withheld: response.FinishReason == ChatFinishReason.ContentFilter,
            response.Usage?.TotalTokenCount);
    }

    private async static Task<AgentResponse> CheckOutputAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, CancellationToken cancellationToken)
    {
        AgentResponse response = await innerAgent.RunAsync(messages, session, options, cancellationToken);

        if (!PhoneNumber().IsMatch(response.Text))
        {
            return response;
        }

        // Model zaten çalıştı, bu yüzden token kullanımını koru.
        return new AgentResponse(new ChatMessage(ChatRole.Assistant, "Kuryenin telefon numarasını paylaşamam. Lütfen müşteri hizmetlerini arayın."))
        {
            FinishReason = ChatFinishReason.ContentFilter,
            Usage = response.Usage
        };
    }

    [GeneratedRegex(@"\b\d{3}-\d{4}\b")]
    private static partial Regex PhoneNumber();
}

public record CheckAnswerResponse(string Answer, bool Withheld, long? TotalTokens);

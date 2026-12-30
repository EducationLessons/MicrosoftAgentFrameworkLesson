// Hızlı kapı: modelin etrafındaki kodu kontrol eder. Modelin yerinde bir senaryo vardır; bu yüzden ücretsizdir ve hep aynı sonucu verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

public static class FastCheck
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/fast-check", RunAsync);
    }

    public async static Task<FastCheckReport> RunAsync(CancellationToken cancellationToken)
    {
        // "Model" önce bir tool ister, sonra cevap verir.
        var call = new FunctionCallContent("call-1", "GetFreeTimes", new Dictionary<string, object?> { ["day"] = "Salı" });
        using var model = new ScriptedChatClient(
            new ChatMessage(ChatRole.Assistant, [call]),
            new ChatMessage(ChatRole.Assistant, "Salı 10:00 boş."));

        AIAgent agent = BookingAgent.Create(model, BookingAgent.BookingRule);
        AgentResponse response = await agent.RunAsync("Salı günü boş saat var mı?", cancellationToken: cancellationToken);

        // Agent'ın modele gönderdikleri: tool'lar ve çağrının sonucu.
        ChatOptions? options = model.Requests[0].Options;
        FunctionResultContent? toolResult = model.Requests[^1].Messages.SelectMany(message => message.Contents).OfType<FunctionResultContent>().SingleOrDefault();

        return new FastCheckReport(
            options?.Instructions?.Contains(BookingAgent.BookingRule) == true,
            [.. (options?.Tools ?? []).Select(tool => tool.Name)],
            toolResult?.Result?.ToString(),
            response.Text);
    }
}

public record FastCheckReport(bool BookingRuleSent, string[] Tools, string? ToolResult, string Answer);

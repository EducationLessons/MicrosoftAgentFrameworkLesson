// Bir stream'i bilerek keser ve son token ile kaldığı yerden sürdürür.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_38_BackgroundResponses;

public static class ResumeAfterBreak
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/resume-after-break", RunAsync);
    }

    private async static Task<ResumedAnswer> RunAsync(
        string question,
        [FromKeyedServices(BackgroundAgent.ClientKey)] IChatClient chatClient,
        CancellationToken cancellationToken,
        int breakAfter = 8)
    {
        AIAgent agent = BackgroundAgent.Create(chatClient);
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        var options = new AgentRunOptions { AllowBackgroundResponses = true };

        var beforeBreak = new List<AgentResponseUpdate>();
        var afterBreak = new List<AgentResponseUpdate>();
        ResponseContinuationToken? lastToken = null;

        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(question, session, options, cancellationToken))
        {
            beforeBreak.Add(update);

            // Son update'te token yoktur: cevap tamamdır ve sürdürülecek bir şey kalmaz.
            lastToken = update.ContinuationToken;

            // Döngüden çıkmak, kopan bir bağlantı gibi stream'i kapatır.
            if (beforeBreak.Count == breakAfter)
            {
                break;
            }
        }

        if (lastToken is not null)
        {
            // Kimse dinlemezken de sağlayıcı çalışmaya devam eder.
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            options.ContinuationToken = lastToken;

            await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(session, options, cancellationToken))
            {
                afterBreak.Add(update);
            }
        }

        // Session iki yarım değil, tek ve tam bir cevap tutar.
        session.TryGetInMemoryChatHistory(out List<ChatMessage>? history);

        return new ResumedAnswer(
            string.Concat(beforeBreak), string.Concat(afterBreak), lastToken?.ToBytes().Length, history?.Select(message => message.Text));
    }
}

public record ResumedAnswer(string BeforeBreak, string AfterBreak, int? TokenBytes, IEnumerable<string>? Session);

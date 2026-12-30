// OpenRouter'daki gerçek bir modelde background response'a izin verir ve hiçbir şeyin değişmediğini gösterir.

using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_38_BackgroundResponses;

public static class AskOpenRouter
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-openrouter", AskAsync);
    }

    private async static Task<DirectAnswer> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = BackgroundAgent.Create(chatClient);

        // Background response'a izin veren bir çalıştırma session ister.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        var options = new AgentRunOptions { AllowBackgroundResponses = true };

        var watch = Stopwatch.StartNew();
        AgentResponse response = await agent.RunAsync(question, session, options, cancellationToken);

        // Bu seçenek yalnızca bir izindir. Token yoksa bu, cevabın tamamıdır.
        return new DirectAnswer(response.ContinuationToken is not null, watch.ElapsedMilliseconds, response.Text);
    }
}

public record DirectAnswer(bool HasToken, long Milliseconds, string Answer);

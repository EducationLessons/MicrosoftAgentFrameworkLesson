// Tek bir session'da iki soru sorar. Konuşmayı uzak agent saklar, biz yalnızca kimliğini tutarız.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.A2A;

namespace Part2.AgentFramework.Api.Lessons.L2_37_CallingRemoteAgentsA2A;

public static class ContinueConversation
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/continue-conversation", AskTwiceAsync);
    }

    private async static Task<ConversationResponse> AskTwiceAsync(
        string first, string second, ContractReviewAgent contractReview, CancellationToken cancellationToken)
    {
        AIAgent agent = await contractReview.ConnectAsync(cancellationToken);
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);

        AgentResponse firstAnswer = await agent.RunAsync(first, session, cancellationToken: cancellationToken);
        AgentResponse secondAnswer = await agent.RunAsync(second, session, cancellationToken: cancellationToken);

        // Bu kimliği ilk cevabında uzak taraf seçti. Session onu ikinci soruyla birlikte geri gönderdi.
        string? contextId = (session as A2AAgentSession)?.ContextId;

        return new ConversationResponse(firstAnswer.Text, secondAnswer.Text, contextId);
    }
}

public record ConversationResponse(string FirstAnswer, string SecondAnswer, string? ContextId);

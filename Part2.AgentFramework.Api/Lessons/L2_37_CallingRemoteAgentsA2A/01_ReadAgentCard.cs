// Agent card'ı okur: uzak agent kimdir, ne yapabilir ve nerededir. Model çağrılmaz.

using A2A;

namespace Part2.AgentFramework.Api.Lessons.L2_37_CallingRemoteAgentsA2A;

public static class ReadAgentCard
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/read-agent-card", ReadAsync);
    }

    private async static Task<AgentCardResponse> ReadAsync(ContractReviewAgent contractReview, CancellationToken cancellationToken)
    {
        AgentCard card = await contractReview.GetCardAsync(cancellationToken);

        return new AgentCardResponse(
            card.Name,
            card.Description,
            card.Capabilities.Streaming,
            [.. card.Skills.Select(skill => $"{skill.Name}: {skill.Description}")],
            [.. card.SupportedInterfaces.Select(address => $"{address.ProtocolBinding} {address.Url}")]);
    }
}

public record AgentCardResponse(string Name, string Description, bool? Streaming, string[] Skills, string[] Interfaces);

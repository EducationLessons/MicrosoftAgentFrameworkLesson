// Group chat: iki agent aynı konuşmayı paylaşır ve manager sırayla söz verir.

using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_36_GroupChatMagentic;

public static class RoundRobin
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/round-robin", RunAsync);
    }

    private async static Task<IResult> RunAsync(string product, IChatClient chatClient, CancellationToken cancellationToken)
    {
        using var meter = new UsageMeter(chatClient);

        // Manager, agent'lara AddParticipants sırasıyla söz verir ve altı turdan sonra durur.
        Workflow workflow = AgentWorkflowBuilder
            .CreateGroupChatBuilderWith(agents => new RoundRobinGroupChatManager(agents) { MaximumIterationCount = 6 })
            .AddParticipants(ProductTextTeam.CreateWriter(meter), ProductTextTeam.CreateReviewer(meter))
            .WithName("RoundRobin")
            .Build();

        List<ChatMessage>? conversation = await ProductTextTeam.TalkAsync(workflow, $"Şu ürün için bir metin yaz: {product}", cancellationToken);

        return conversation is null
            ? Results.Problem("Ekip işi bitiremedi.", statusCode: StatusCodes.Status502BadGateway)
            : Results.Ok(new TeamTalk(
                ProductTextTeam.IsApproved(conversation[^1]),
                conversation.Select(message => new Line(message.AuthorName, message.Text)),
                meter.Total));
    }
}

// Kendi kuralınız: denetçi onaylayınca konuşma biter, tur sınırı yine de kalır.

using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_36_GroupChatMagentic;

public static class StopOnApproval
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stop-on-approval", RunAsync);
    }

    private async static Task<IResult> RunAsync(string product, IChatClient chatClient, CancellationToken cancellationToken)
    {
        using var meter = new UsageMeter(chatClient);

        // Manager her turdan önce bu kurala bakar. MaximumIterationCount kesin sınır olarak kalır.
        Workflow workflow = AgentWorkflowBuilder
            .CreateGroupChatBuilderWith(agents => new RoundRobinGroupChatManager(
                agents,
                (_, history, _) => ValueTask.FromResult(ProductTextTeam.IsApproved(history.LastOrDefault())))
            {
                MaximumIterationCount = 6
            })
            .AddParticipants(ProductTextTeam.CreateWriter(meter), ProductTextTeam.CreateReviewer(meter))
            .WithName("StopOnApproval")
            .Build();

        List<ChatMessage>? conversation = await ProductTextTeam.TalkAsync(workflow, $"Şu ürün için bir metin yaz: {product}", cancellationToken);

        // Onay yoksa son metin yalnızca bir taslaktır. Bunu çağırana söyleyin.
        return conversation is null
            ? Results.Problem("Ekip işi bitiremedi.", statusCode: StatusCodes.Status502BadGateway)
            : Results.Ok(new TeamTalk(
                ProductTextTeam.IsApproved(conversation[^1]),
                conversation.Select(message => new Line(message.AuthorName, message.Text)),
                meter.Total));
    }
}

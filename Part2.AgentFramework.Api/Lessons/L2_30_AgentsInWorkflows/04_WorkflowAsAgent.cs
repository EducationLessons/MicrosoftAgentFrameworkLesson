// Agent olarak workflow: çağıran bir agent görür, içeride ise kod ve bir agent çalışır.

using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_30_AgentsInWorkflows;

public static class WorkflowAsAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/workflow-as-agent", RunAsync);
    }

    private async static Task<IResult> RunAsync(string message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var addDecision = new AddDecision();
        AIAgent replyWriter = ReplyWriter.Create(chatClient);

        AIAgent refundDesk = new WorkflowBuilder(addDecision)
            .AddEdge(addDecision, replyWriter)
            .WithTelemetry("WorkflowAsAgent")
            .Build()
            .AsAIAgent(name: "RefundDesk");

        // Normal bir agent çağrısı: TurnToken'ı framework gönderir ve event'leri bir cevaba çevirir.
        AgentResponse response = await refundDesk.RunAsync(message, cancellationToken: cancellationToken);

        // Bir adım hata verirse RunAsync exception fırlatmaz. Cevabın içinde bir ErrorContent gelir.
        return response.Messages.SelectMany(item => item.Contents).OfType<ErrorContent>().Any()
            ? Results.Problem("Cevap yazılamadı.", statusCode: StatusCodes.Status502BadGateway)
            : Results.Ok(response.Text);
    }
}

// ChatProtocolExecutor, bir agent gibi mesajları saklar ve TurnToken'ı bekler. AsAIAgent, ilk adımda bunu ister.
internal sealed partial class AddDecision() : ChatProtocolExecutor("AddDecision")
{
    protected override async ValueTask TakeTurnAsync(
        List<ChatMessage> messages, IWorkflowContext context, bool? emitEvents, CancellationToken cancellationToken = default)
    {
        string number = OrderNumber().Match(messages[^1].Text).Value;
        Order? order = int.TryParse(number, CultureInfo.InvariantCulture, out int orderId) ? Shop.FindOrder(orderId) : null;
        string decision = order is null ? "Sipariş bulunamadı. Doğru sipariş numarasını iste." : Shop.CheckRefund(order);

        // Bu metot bitince temel sınıf TurnToken'ı kendisi iletir.
        messages.Add(new ChatMessage(ChatRole.User, $"Karar: {decision}"));
        await context.SendMessageAsync(messages, cancellationToken);
    }

    [GeneratedRegex(@"\b\d{4}\b")]
    private static partial Regex OrderNumber();
}

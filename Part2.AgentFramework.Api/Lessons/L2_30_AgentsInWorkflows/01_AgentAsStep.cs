// Adım olarak agent: kod karar verir, agent mesajı alır ve TurnToken gelince cevabı yazar.

using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_30_AgentsInWorkflows;

public static class AgentAsStep
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/agent-as-step", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, bool sendTurnToken, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        var checkRefund = new CheckRefund(sendTurnToken ? new TurnToken() : null);

        // Framework, agent'ı bir executor'ın içine koyar. Bu seçenek, cevabın tamamını bir event olarak ister.
        ExecutorBinding replyWriter = ReplyWriter.Create(chatClient)
            .BindAsExecutor(new AIAgentHostOptions { EmitAgentResponseEvents = true });

        Workflow workflow = new WorkflowBuilder(checkRefund)
            .AddEdge(checkRefund, replyWriter)
            .WithTelemetry("AgentAsStep")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(run.OutgoingEvents.Select(Describe).OfType<string>());
    }

    private static string? Describe(WorkflowEvent workflowEvent) => workflowEvent switch
    {
        ExecutorInvokedEvent invoked => $"{invoked.ExecutorId} başladı, mesaj: {invoked.Data?.GetType().Name}",
        AgentResponseEvent agentResponse => $"{agentResponse.ExecutorId} cevapladı: {agentResponse.Response.Text}",
        WorkflowErrorEvent error => $"Workflow durdu: {error.Exception?.Message}",
        _ => null
    };
}

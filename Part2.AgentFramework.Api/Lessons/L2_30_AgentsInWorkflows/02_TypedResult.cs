// Agent çağıran kendi executor'ınız: cevap bir C# türüdür, bu yüzden bir koşul onu okuyabilir.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_30_AgentsInWorkflows;

public static class TypedResult
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/typed-result", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, string message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        AIAgent reader = chatClient
            .AsAIAgent(name: "MessageReader", instructions: "Bir online mağazada müşteri mesajlarını okuyorsun.")
            .WithTelemetry();

        Func<CustomerRequest, string> replace = _ => $"Yeni ürün gönderilir: {order.Product}.";
        Func<CustomerRequest, string> check = _ => Shop.CheckRefund(order);

        var readMessage = new ReadMessage(reader);
        ExecutorBinding sendReplacement = replace.BindAsExecutor("SendReplacement");
        ExecutorBinding checkRefund = check.BindAsExecutor("CheckRefund");

        // Model yalnızca mesajı okur. Yolu bu koşullar seçer.
        Workflow workflow = new WorkflowBuilder(readMessage)
            .AddEdge<CustomerRequest>(readMessage, sendReplacement, request => request is { ArrivedDamaged: true })
            .AddEdge<CustomerRequest>(readMessage, checkRefund, request => request is { ArrivedDamaged: false })
            .WithOutputFrom(readMessage, sendReplacement, checkRefund)
            .WithTelemetry("TypedResult")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, message, cancellationToken: cancellationToken);

        return run.OutgoingEvents.OfType<WorkflowErrorEvent>().Any()
            ? Results.Problem("Mesaj işlenemedi.", statusCode: StatusCodes.Status502BadGateway)
            : Results.Ok(run.OutgoingEvents.OfType<WorkflowOutputEvent>().Select(output => new StepOutput(output.ExecutorId, output.Data)));
    }
}

// Agent bir alandır. TurnToken gerekmez, çünkü agent'ı ne zaman çağıracağına bu sınıf karar verir.
internal sealed class ReadMessage(AIAgent agent) : Executor<string, CustomerRequest>("ReadMessage")
{
    public override async ValueTask<CustomerRequest> HandleAsync(string message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        AgentResponse<CustomerRequest> response = await agent.RunAsync<CustomerRequest>(message, cancellationToken: cancellationToken);

        return response.Result;
    }
}

public record CustomerRequest(
    [property: Description("Yalnızca müşteri ürünün kırık ya da bozuk geldiğini söylüyorsa true.")] bool ArrivedDamaged,
    [property: Description("Müşterinin isteği, en fazla on kelime.")] string Summary);

public record StepOutput(string Executor, object? Output);

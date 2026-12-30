// İki agent'ın metnini, model yazarken server-sent events ile çağırana gönderir.

using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_30_AgentsInWorkflows;

public static class StreamAgentText
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-agent-text", Stream);
    }

    private static IResult Stream(int orderId, IChatClient chatClient, CancellationToken cancellationToken)
    {
        return Shop.FindOrder(orderId) is { } order
            ? Results.ServerSentEvents(StreamRunAsync(order, chatClient, cancellationToken))
            : Shop.OrderNotFound(orderId);
    }

    private async static IAsyncEnumerable<SseItem<string>> StreamRunAsync(
        Order order, IChatClient chatClient, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        // emitEvents: true, agent'lardan metni parça parça ister. Her agent token'ı bir sonrakine verir.
        var checkRefund = new CheckRefund(new TurnToken(emitEvents: true));

        // Varsayılan olarak bir agent, aldığı mesajları da iletir. Çevirmene yalnızca cevap gerekir.
        ExecutorBinding replyWriter = ReplyWriter.Create(chatClient)
            .BindAsExecutor(new AIAgentHostOptions { ForwardIncomingMessages = false });

        AIAgent translator = chatClient
            .AsAIAgent(name: "Translator", instructions: "Mesajı İngilizceye çevir. Yalnızca çeviriyi yaz.")
            .WithTelemetry();

        Workflow workflow = new WorkflowBuilder(checkRefund)
            .AddEdge(checkRefund, replyWriter)
            .AddEdge(replyWriter, translator)
            .WithTelemetry("StreamAgentText")
            .Build();

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, order, cancellationToken: cancellationToken);

        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            switch (workflowEvent)
            {
                // Event türü olarak agent'ın adını gönderin, böylece çağıran iki metni ayırabilir.
                case AgentResponseUpdateEvent { Update: { Text.Length: > 0 } update }:
                    yield return new SseItem<string>(update.Text, update.AuthorName);
                    break;
                case WorkflowErrorEvent:
                    yield return new SseItem<string>("Cevap yazılamadı.", "error");
                    break;
            }
        }
    }
}

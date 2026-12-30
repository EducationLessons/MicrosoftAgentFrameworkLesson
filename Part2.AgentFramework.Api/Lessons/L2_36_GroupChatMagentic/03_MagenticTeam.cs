// Magentic: manager da bir modeldir. Plan yapar, agent seçer ve işin bitip bitmediğini kontrol eder.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Specialized.Magentic;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_36_GroupChatMagentic;

public static class MagenticTeam
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/magentic-team", RunAsync);
    }

    private async static Task<IResult> RunAsync(string question, int maxRounds, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Her tur para harcar. Çağıranın istediği sayıyı vermesine izin vermeyin.
        if (maxRounds is < 1 or > 6)
        {
            return Results.Problem("maxRounds 1 ile 6 arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        using var meter = new UsageMeter(chatClient);

        AIAgent manager = meter.AsAIAgent(name: "Manager", instructions: "Bir online mağazanın küçük bir ekibini yönetiyorsun. Türkçe yaz.").WithTelemetry();

        // Manager, ada ve açıklamaya bakarak seçer. Agent'ların talimatlarını ve tool'larını görmez.
        AIAgent orderClerk = meter.AsAIAgent(
            name: "OrderClerk",
            description: "Siparişlere bakabilir. Stok hakkında bilgisi yoktur.",
            instructions: "Senden isteneni araştır. Tek cümleyle cevap ver.",
            tools: [AIFunctionFactory.Create(ShopData.FindOrder)]).WithTelemetry();

        AIAgent stockClerk = meter.AsAIAgent(
            name: "StockClerk",
            description: "Bir ürünün stokuna ve teslimat süresine adıyla bakabilir. Siparişler hakkında bilgisi yoktur.",
            instructions: "Senden isteneni araştır. Tek cümleyle cevap ver.",
            tools: [AIFunctionFactory.Create(ShopData.FindStock)]).WithTelemetry();

        Workflow workflow = new MagenticWorkflowBuilder(manager)
            .AddParticipants(orderClerk, stockClerk)
            .RequirePlanSignoff(false)
            .WithMaxRounds(maxRounds)
            .WithMaxStalls(1)
            .WithMaxResets(2)
            .WithName("MagenticTeam")
            .Build();

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            workflow, new ChatMessage(ChatRole.User, question), cancellationToken: cancellationToken);
        await run.TrySendMessageAsync(new TurnToken(emitEvents: false));

        var steps = new List<string>();
        var finished = false;
        string? answer = null;

        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            switch (workflowEvent)
            {
                case MagenticPlanCreatedEvent:
                    steps.Add("Manager plan yaptı");
                    break;
                case MagenticReplannedEvent:
                    steps.Add("Manager yeni bir plan yaptı");
                    break;
                case MagenticProgressLedgerUpdatedEvent { ProgressLedger: var ledger }:
                    finished = ledger.IsRequestSatisfied;
                    steps.Add(finished ? "Manager: iş bitti" : $"Manager, {ledger.NextSpeaker} için: {ledger.InstructionOrQuestion}");
                    break;
                case WorkflowOutputEvent output when output.Is(out List<ChatMessage>? messages):
                    answer = messages[^1].Text;
                    break;
            }
        }

        // Çalıştırmayı bir sınır durdurursa cevap yalnızca bu sınırı söyleyen bir cümledir. Finished o zaman false olur.
        return answer is null
            ? Results.Problem("Ekip işi bitiremedi.", statusCode: StatusCodes.Status502BadGateway)
            : Results.Ok(new TeamAnswer(finished, answer, steps, meter.Total));
    }
}

public record TeamAnswer(bool Finished, string Answer, IEnumerable<string> Steps, Usage Usage);

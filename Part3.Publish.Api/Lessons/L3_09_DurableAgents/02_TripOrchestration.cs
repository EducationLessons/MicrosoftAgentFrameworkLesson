// Gezi talebinin üç adımı: plan, onay, mesaj. Scheduler biten her adımın sonucunu kaydeder.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DurableTask;
using Microsoft.DurableTask;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

internal static class TripOrchestration
{
    public const string Name = "TripRequest";
    public const string ApprovalEvent = "Approval";

    // Bu metot her beklemeden sonra baştan çalışır. Bu yüzden kendisi saat, rastgele değer ve I/O kullanmaz.
    public async static Task<TripResult> RunAsync(TaskOrchestrationContext context, TripInput input)
    {
        DurableAIAgent agent = context.GetAgent(TripAgent.Name);
        AgentSession session = await agent.CreateSessionAsync();

        context.SetCustomStatus(new TripProgress("1/3: plan yazılıyor"));
        AgentResponse plan = await agent.RunAsync($"{input.City} için bir günlük iş gezisi planla.", session);
        long planTokens = plan.Usage?.TotalTokenCount ?? 0;

        context.SetCustomStatus(new TripProgress("2/3: onay bekleniyor", plan.Text, planTokens));
        bool approved;
        try
        {
            approved = await context.WaitForExternalEvent<bool>(ApprovalEvent, TimeSpan.FromSeconds(input.ApprovalSeconds));
        }
        catch (OperationCanceledException)
        {
            return new TripResult("Kapandı: zamanında kimse cevap vermedi", null, planTokens, 0);
        }

        if (!approved)
        {
            return new TripResult("Kapandı: reddedildi", null, planTokens, 0);
        }

        context.SetCustomStatus(new TripProgress("3/3: seyahat ofisine mesaj yazılıyor", plan.Text, planTokens));
        AgentResponse message = await agent.RunAsync("Plan onaylandı. Seyahat ofisine rezervasyon mesajını yaz.", session);

        return new TripResult("Bitti", message.Text, planTokens, message.Usage?.TotalTokenCount ?? 0);
    }
}

public record TripInput(string City, int ApprovalSeconds);

public record TripProgress(string Step, string? Plan = null, long PlanTokens = 0);

public record TripResult(string Outcome, string? Message, long PlanTokens, long MessageTokens);

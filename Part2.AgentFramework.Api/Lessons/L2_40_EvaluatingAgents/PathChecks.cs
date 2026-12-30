// Model kullanmayan kontroller: cevapta bilgi var mı, doğru tool doğru argümanla çağrıldı mı, istenmeyen iptal var mı?

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public static class PathChecks
{
    // Uygulamanın içinde çalışır ve model çağırmaz.
    public static LocalEvaluator Create()
    {
        return new LocalEvaluator(
            EvalChecks.ContainsExpected(),
            EvalChecks.ToolCallArgsMatch(),
            FunctionEvaluator.Create("no_unwanted_cancel", HasNoUnwantedCancel));
    }

    public static IEnumerable<FunctionCallContent> GetToolCalls(EvalItem item)
    {
        return item.Conversation.SelectMany(message => message.Contents).OfType<FunctionCallContent>();
    }

    // ToolCallArgsMatch fazladan çağrıları görmezden gelir; bu yüzden tehlikeli tool kendi kontrolünü ister.
    private static EvalCheckResult HasNoUnwantedCancel(EvalItem item)
    {
        bool expected = item.ExpectedToolCalls?.Any(call => call.Name == "CancelOrder") == true;
        bool called = GetToolCalls(item).Any(call => call.Name == "CancelOrder");

        return called && !expected
            ? new EvalCheckResult(false, "Agent bir siparişi iptal etti, ama bunu kimse istemedi.", "no_unwanted_cancel")
            : new EvalCheckResult(true, "İstenmeyen iptal yok.", "no_unwanted_cancel");
    }
}

// Görselleştirme: hazır bir workflow'u çalıştırmadan Mermaid ya da DOT metnine çevirir.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class Visualize
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/visualize", Draw);
    }

    // Workflow çalışmaz: metin yalnızca executor'lardan ve edge'lerden üretilir.
    private static string Draw(string format = "mermaid")
    {
        Workflow workflow = RefundTotalWorkflow.Create(RefundTotalWorkflow.AddUpFactory());

        return format == "dot" ? workflow.ToDotString() : workflow.ToMermaidString();
    }
}

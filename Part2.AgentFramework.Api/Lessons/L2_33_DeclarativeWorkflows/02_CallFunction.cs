// YAML dosyasındaki bir adım, bir C# fonksiyonunu çağırır.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_33_DeclarativeWorkflows;

public static class CallFunction
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/call-function", RunAsync);
    }

    private async static Task<YamlRun> RunAsync(int orderId, YamlWorkflows workflows, CancellationToken cancellationToken)
    {
        // Metodun adı, YAML dosyasındaki addır: FindOrder.
        AIFunction findOrder = AIFunctionFactory.Create(Shop.FindOrder);

        return await workflows.RunAsync("02-refund-order.yaml", orderId, [findOrder], cancellationToken);
    }
}

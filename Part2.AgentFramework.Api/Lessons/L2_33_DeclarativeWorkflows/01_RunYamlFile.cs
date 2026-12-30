// Bir YAML dosyasını yükler ve çalıştırır. Kural dosyadadır, C# kodunda değildir.

using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Declarative;

namespace Part2.AgentFramework.Api.Lessons.L2_33_DeclarativeWorkflows;

public static class RunYamlFile
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/run-yaml-file", RunAsync);
    }

    private async static Task<IResult> RunAsync(int daysSinceDelivery, YamlWorkflows workflows, CancellationToken cancellationToken)
    {
        // YAML dosyası normal bir Workflow nesnesine dönüşür.
        Workflow workflow = workflows.Load<int>("01-refund-rule.yaml");

        // Buradan sonrası, C# ile yazılmış bir workflow ile aynıdır.
        await using Run run = await InProcessExecution.RunAsync(workflow, daysSinceDelivery, cancellationToken: cancellationToken);

        if (run.OutgoingEvents.OfType<WorkflowErrorEvent>().FirstOrDefault() is { } error)
        {
            throw new InvalidOperationException("İade workflow'u hata verdi.", error.Exception);
        }

        // Dosyadaki her action için bir event, her SendMessage için de bir event gelir.
        return Results.Ok(new YamlRun(
            [.. run.OutgoingEvents.OfType<DeclarativeActionInvokedEvent>().Select(action => action.ActionId)],
            [.. run.OutgoingEvents.OfType<MessageActivityEvent>().Select(message => message.Message)]));
    }
}

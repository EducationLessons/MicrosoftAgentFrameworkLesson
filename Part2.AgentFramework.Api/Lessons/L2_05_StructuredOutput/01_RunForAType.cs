// RunAsync<T> ile agent'ın cevabını doğrudan bir C# türü olarak alır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;

public static class RunForAType
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/run-for-a-type", RunAsync);
    }

    private async static Task<IResult> RunAsync(string? task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("'task' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Agent işini bilir. Hiçbir cevap türünü bilmez.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "İnsanların günlük işlere hazırlanmasına yardım ediyorsun. Her listede en fazla beş öğe kullan.")
            .WithTelemetry();

        // Her çalıştırma kendi cevabının türünü seçer.
        AgentResponse<TaskPlan> plan = await agent.RunAsync<TaskPlan>(
            $"Bu görevi adımlara böl: {task}", cancellationToken: cancellationToken);

        AgentResponse<List<string>> shopping = await agent.RunAsync<List<string>>(
            $"Bu görev için ne satın almam gerekiyor? {task}", cancellationToken: cancellationToken);

        // Cevaplar normal C# nesneleridir, bu yüzden kod onlarla hesap yapabilir.
        int totalMinutes = plan.Result.Steps.Sum(step => step.Minutes);

        return Results.Ok(new RunForATypeResponse(plan.Result, totalMinutes, shopping.Result));
    }
}

public record RunForATypeResponse(TaskPlan Plan, int TotalMinutes, IReadOnlyList<string> ShoppingList);

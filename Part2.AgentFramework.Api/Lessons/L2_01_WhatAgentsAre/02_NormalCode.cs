namespace Part2.AgentFramework.Api.Lessons.L2_01_WhatAgentsAre;

public static class NormalCode
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/normal-code", FindFirstTask);
    }

    // You know the steps, so you can write them down. No model, no cost, and always the same result.
    private static IResult FindFirstTask(int taskId)
    {
        BoardTask? task = TaskBoard.GetTask(taskId);

        while (task?.WaitsForTaskId is { } waitsFor)
        {
            task = TaskBoard.GetTask(waitsFor);
        }

        return task is null
            ? Results.Problem($"Task {taskId} was not found.", statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(task);
    }
}

// Adımlar önceden belliyse agent yerine normal kodun yeterli olduğunu gösterir.

namespace Part2.AgentFramework.Api.Lessons.L2_01_WhatAgentsAre;

public static class NormalCode
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/normal-code", FindFirstTask);
    }

    // Adımları biliyorsunuz, yani yazabilirsiniz. Model yok, maliyet yok ve sonuç hep aynı.
    private static IResult FindFirstTask(int taskId)
    {
        BoardTask? task = TaskBoard.GetTask(taskId);

        while (task?.WaitsForTaskId is { } waitsFor)
        {
            task = TaskBoard.GetTask(waitsFor);
        }

        return task is null
            ? Results.Problem($"{taskId} numaralı görev bulunamadı.", statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(task);
    }
}

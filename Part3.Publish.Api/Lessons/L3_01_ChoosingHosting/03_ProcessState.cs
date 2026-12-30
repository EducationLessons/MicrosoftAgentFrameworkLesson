// Bu process'in şu anda neleri bildiğini gösterir. Yeniden başlatmadan önce ve sonra çağırın.

using System.Diagnostics;

namespace Part3.Publish.Api.Lessons.L3_01_ChoosingHosting;

public static class ProcessState
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/process-state", Read);
    }

    private static ProcessReport Read()
    {
        using var process = Process.GetCurrentProcess();

        return new ProcessReport(
            process.Id,
            process.StartTime,
            [.. ProcessMemory.Conversations.Keys],
            [.. ProcessMemory.TripRequests.Values]);
    }
}

public record ProcessReport(int ProcessId, DateTime StartedAt, Guid[] Conversations, TripRequest[] TripRequests);

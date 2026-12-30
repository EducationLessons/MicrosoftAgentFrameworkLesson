// Bu dersin her endpoint'inden önce çalışır. Bu kontrol olmasa, scheduler çalışmıyorken istekler askıda kalırdı.

using Grpc.Core;
using Microsoft.DurableTask.Client;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

internal static class SchedulerCheck
{
    public async static ValueTask<object?> RunAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        DurableTaskClient client = context.HttpContext.RequestServices.GetRequiredService<DurableTaskClient>();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));

        try
        {
            // Böyle bir ID yoktur. Önemli olan yalnızca scheduler'ın cevap vermesidir.
            await client.GetInstanceAsync("scheduler-check", timeout.Token);
        }
        catch (Exception exception) when (exception is RpcException or OperationCanceledException)
        {
            return Results.Problem("Durable Task Scheduler cevap vermiyor. Dashboard'dan 'durable-task-scheduler' kaynağını başlatın.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        return await next(context);
    }
}

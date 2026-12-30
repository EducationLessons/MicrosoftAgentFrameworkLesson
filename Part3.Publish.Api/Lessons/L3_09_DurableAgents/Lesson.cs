// Ders 3.9 (Durable agent'lar): agent'ı ve orchestration'ları kaydeder, endpoint'leri /3-09 altında toplar.

using Microsoft.Agents.AI.DurableTask;
using Microsoft.DurableTask.Client.AzureManaged;
using Microsoft.DurableTask.Worker;
using Microsoft.DurableTask.Worker.AzureManaged;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

public static class Lesson
{
    public static void AddLesson309(this WebApplicationBuilder builder)
    {
        string scheduler = builder.Configuration.GetConnectionString("durable-task-scheduler")
            ?? throw new InvalidOperationException("'durable-task-scheduler' bağlantı metni eksik. Uygulamayı AppHost üzerinden başlatın.");

        builder.Services.ConfigureDurableAgents(
            options => options.AddAIAgentFactory(TripAgent.Name, services => TripAgent.Create(services.GetRequiredService<IChatClient>())),
            workerBuilder: worker =>
            {
                worker.UseDurableTaskScheduler(scheduler);
                worker.AddTasks(tasks =>
                {
                    tasks.AddOrchestratorFunc<TripInput, TripResult>(TripOrchestration.Name, TripOrchestration.RunAsync);
                    tasks.AddOrchestratorFunc<bool>(SendBooking.OrchestrationName, SendBooking.RunAsync);
                    tasks.AddActivityFunc<Booking>(SendBooking.ActivityName, SendBooking.SendToTravelOfficeAsync);
                });
            },
            clientBuilder: client => client.UseDurableTaskScheduler(scheduler));

        // Information seviyesinde extension, kullanıcı mesajlarını ve cevapları log'a yazar.
        // Warning seviyesinde de emulator çalışmadığı sürece "bağlanamadım" uyarıları yazar. Diğer derslerin log'u temiz kalsın.
        builder.Logging.AddFilter("Microsoft.DurableTask", LogLevel.Error);
    }

    public static void MapLesson309(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/3-09");
        lesson.AddEndpointFilter(SchedulerCheck.RunAsync);

        Chat.Map(lesson);
        StartTripRequest.Map(lesson);
        TripRequestState.Map(lesson);
        AnswerTripRequest.Map(lesson);
        SendBooking.Map(lesson);
    }
}

// Ders 3.3 (Background service içinde agent): kuyruğu, işçileri ve veritabanını kaydeder, endpoint'leri /3-03 altında toplar.

using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

public static class Lesson
{
    public static void AddLesson303(this WebApplicationBuilder builder)
    {
        // Kuyruk bellektedir ve en fazla 20 iş alır. Endpoint yazar, background service okur.
        builder.Services.AddSingleton(Channel.CreateBounded<QueuedJob>(20));

        // İşlerin durumu ve sonuçları bir dosyadadır, bu yüzden yeniden başlatmadan sonra da okunabilir.
        string file = Path.Combine(Path.GetTempPath(), "lesson-3-03.db");
        builder.Services.AddDbContext<JobsContext>(options => options.UseSqlite($"Data Source={file}"));
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);

        builder.Services.AddScoped<ComplaintHandler>();
        builder.Services.AddHostedService<JobWorker>();
        builder.Services.AddHostedService<SummaryWorker>();
    }

    public static void MapLesson303(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/3-03");

        StartJob.Map(lesson);
        JobStates.Map(lesson);
        LatestSummary.Map(lesson);
    }
}

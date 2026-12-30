// Ders 1.25 (Modeller arasında routing ve failover): model istemcilerini ve router'ları kaydeder, endpoint'leri /1-25 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover.Failover;
using Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover.Routing;

namespace Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover;

public static class Lesson
{
    public static void AddLesson125(this WebApplicationBuilder builder)
    {
        ModelClients.AddClients(builder);

        RouteByRule.AddClient(builder.Services);
        RouteByMeaning.AddClient(builder.Services);
        FailoverToNextModel.AddClient(builder.Services);
        SkipFailedModel.AddClient(builder.Services);
    }

    public static void MapLesson125(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-25");

        RouteByRule.Map(lesson);
        RouteByMeaning.Map(lesson);
        FailoverToNextModel.Map(lesson);
        SkipFailedModel.Map(lesson);
    }
}

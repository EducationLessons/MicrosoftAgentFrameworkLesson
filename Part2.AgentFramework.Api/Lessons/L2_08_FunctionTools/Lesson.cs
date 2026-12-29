// Ders 2.8 (Function tool'lar): oda servislerini kaydeder ve dersin endpoint'lerini /2-08 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

public static class Lesson
{
    public static void AddLesson208(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<RoomBookings>();
        builder.Services.AddScoped<RoomTools>();
    }

    public static void MapLesson208(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-08");

        AgentOrRunTools.Map(lesson);
        ToolsFromAClass.Map(lesson);
        ChooseTools.Map(lesson);
    }
}

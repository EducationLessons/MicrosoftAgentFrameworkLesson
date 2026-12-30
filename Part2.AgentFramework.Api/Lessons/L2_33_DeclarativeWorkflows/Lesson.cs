// Ders 2.33 (YAML ile workflow): YAML yükleyicisini kaydeder ve dersin endpoint'lerini /2-33 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_33_DeclarativeWorkflows;

public static class Lesson
{
    public static void AddLesson233(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<YamlWorkflows>();
    }

    public static void MapLesson233(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-33");

        RunYamlFile.Map(lesson);
        CallFunction.Map(lesson);
        CallAgent.Map(lesson);
    }
}

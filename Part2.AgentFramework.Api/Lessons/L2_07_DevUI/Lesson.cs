// Ders 2.7 (DevUI ile agent'ları test etme): agent'ları ve DevUI'ı kaydeder, dersin endpoint'ini /2-07 altına ekler.

namespace Part2.AgentFramework.Api.Lessons.L2_07_DevUI;

public static class Lesson
{
    public static void AddLesson207(this WebApplicationBuilder builder)
    {
        RegisterAgents.AddAgents(builder);
        AddDevUi.AddServices(builder);
    }

    public static void MapLesson207(this WebApplication app)
    {
        // DevUI sabit adresler gerektirir, bu yüzden bunlar /2-07 altında değildir: /devui, /meta ve /v1.
        AddDevUi.Map(app);

        RouteGroupBuilder lesson = app.MapGroup("/2-07");

        AskRegisteredAgent.Map(lesson);
    }
}

// Ders 3.13 (CI/CD ve değerlendirme kapıları): dersin endpoint'lerini /3-13 altında toplar.

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

public static class Lesson
{
    public static void MapLesson313(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/3-13");

        FastCheck.Map(lesson);
        RunTheGate.Map(lesson);
        GateStrength.Map(lesson);
    }
}

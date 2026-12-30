// Ders 2.40 (Agent'ları değerlendirme): dersin endpoint'lerini /2-40 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public static class Lesson
{
    public static void MapLesson240(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-40");

        CheckThePath.Map(lesson);
        JudgeTheAnswer.Map(lesson);
        RepeatTheRun.Map(lesson);
        CompareInstructions.Map(lesson);
    }
}

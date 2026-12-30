// Ders 1.24 (prompt engineering temelleri): dersin endpoint'lerini /1-24 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_24_PromptEngineering;

public static class Lesson
{
    public static void MapLesson124(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-24");

        RoleAndRules.Map(lesson);
        ZeroShotVsFewShot.Map(lesson);
        StepByStepReasoning.Map(lesson);
    }
}

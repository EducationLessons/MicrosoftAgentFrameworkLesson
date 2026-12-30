// Ders 2.32 (State, checkpoint ve devam etme): dersin endpoint'lerini /2-32 altında toplar. Hiçbiri model çağırmaz.

namespace Part2.AgentFramework.Api.Lessons.L2_32_CheckpointsAndResuming;

public static class Lesson
{
    public static void MapLesson232(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-32");

        SharedState.Map(lesson);
        SaveCheckpoints.Map(lesson);
        ResumeAfterRestart.Map(lesson);
        ExecutorState.Map(lesson);
        RepeatedStep.Map(lesson);
    }
}

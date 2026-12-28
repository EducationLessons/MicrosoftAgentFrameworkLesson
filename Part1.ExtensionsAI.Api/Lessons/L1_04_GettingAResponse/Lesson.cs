namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;

public static class Lesson
{
    public static void MapLesson104(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-04");

        AskOneQuestion.Map(lesson);
        SystemMessage.Map(lesson);
        TokenUsage.Map(lesson);
    }
}

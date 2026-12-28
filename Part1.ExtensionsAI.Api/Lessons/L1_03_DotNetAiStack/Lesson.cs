namespace Part1.ExtensionsAI.Api.Lessons.L1_03_DotNetAiStack;

public static class Lesson
{
    public static void MapLesson103(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-03");

        AskChatClient.Map(lesson);
        AskAgent.Map(lesson);
    }
}

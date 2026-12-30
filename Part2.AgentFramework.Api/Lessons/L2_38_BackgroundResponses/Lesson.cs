// Ders 2.38 (Background responses): dersin servislerini kaydeder ve endpoint'lerini /2-38 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_38_BackgroundResponses;

public static class Lesson
{
    public static void AddLesson238(this WebApplicationBuilder builder)
    {
        BackgroundAgent.AddChatClient(builder);
        builder.Services.AddSingleton<AnswerJobs>();
    }

    public static void MapLesson238(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-38");

        AskOpenRouter.Map(lesson);
        StartAnswer.Map(lesson);
        CheckAnswer.Map(lesson);
        ResumeAfterBreak.Map(lesson);
    }
}

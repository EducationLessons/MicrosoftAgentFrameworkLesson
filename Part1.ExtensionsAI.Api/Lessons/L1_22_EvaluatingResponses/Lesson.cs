// Ders 1.22 (Cevapları değerlendirme): hakem istemcisini kaydeder ve dersin endpoint'lerini /1-22 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_EvaluatingResponses;

public static class Lesson
{
    public static void AddLesson122(this WebApplicationBuilder builder)
    {
        JudgeClient.Add(builder.Services);
    }

    public static void MapLesson122(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-22");

        CheckWithoutModel.Map(lesson);
        JudgeScore.Map(lesson);
        RepeatTheJudge.Map(lesson);
        ComparePrompts.Map(lesson);
    }
}

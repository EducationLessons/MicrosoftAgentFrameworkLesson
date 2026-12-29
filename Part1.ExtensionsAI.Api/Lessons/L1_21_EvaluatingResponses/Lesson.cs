// Ders 1.21 (Cevapları değerlendirme): hakem istemcisini kaydeder ve dersin endpoint'lerini /1-21 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithJudge;
using Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithoutModel;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses;

public static class Lesson
{
    public static void AddLesson121(this WebApplicationBuilder builder)
    {
        JudgeClient.Add(builder.Services);
    }

    public static void MapLesson121(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-21");

        CheckWithoutModel.Map(lesson);
        JudgeScore.Map(lesson);
        RepeatTheJudge.Map(lesson);
        ComparePrompts.Map(lesson);
    }
}

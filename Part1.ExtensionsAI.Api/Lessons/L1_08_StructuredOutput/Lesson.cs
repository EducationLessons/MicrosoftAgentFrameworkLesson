// Ders 1.8 (Yapılandırılmış çıktı): dersin endpoint'lerini /1-08 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput.Basics;
using Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput.ChecklistSamples;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput;

public static class Lesson
{
    public static void MapLesson108(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-08");

        ClassifyMessage.Map(lesson);
        ExtractTicket.Map(lesson);
        CheckTheResult.Map(lesson);
        StreamTheSteps.Map(lesson);
    }
}

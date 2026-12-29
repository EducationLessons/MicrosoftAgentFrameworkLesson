// Ders 1.5 (Akış hâlinde cevaplar): dersin endpoint'lerini /1-05 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_05_StreamingResponses;

public static class Lesson
{
    public static void MapLesson105(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-05");

        StreamText.Map(lesson);
        FullResponse.Map(lesson);
        StopEarly.Map(lesson);
    }
}

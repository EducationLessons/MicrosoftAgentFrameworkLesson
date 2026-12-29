// Ders 1.9 (Görselleri ve belgeleri okuma): dersin endpoint'lerini /1-09 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class Lesson
{
    public static void MapLesson109(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-09");

        ReadAnImage.Map(lesson);
        ReadAPdf.Map(lesson);
        ImageDetail.Map(lesson);
    }
}

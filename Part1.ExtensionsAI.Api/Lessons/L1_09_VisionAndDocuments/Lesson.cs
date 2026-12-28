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

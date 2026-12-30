// Ders 3.1 (Agent nerede çalışmalı?): dersin endpoint'lerini /3-01 altında toplar.

namespace Part3.Publish.Api.Lessons.L3_01_ChoosingHosting;

public static class Lesson
{
    public static void MapLesson301(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/3-01");

        Chat.Map(lesson);
        StartTripRequest.Map(lesson);
        ProcessState.Map(lesson);
    }
}

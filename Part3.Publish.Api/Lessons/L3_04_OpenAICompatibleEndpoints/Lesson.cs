// Ders 3.4 (OpenAI uyumlu endpoint'ler): iki agent'ı kaydeder ve protokolleri /3-04 altında açar.

namespace Part3.Publish.Api.Lessons.L3_04_OpenAICompatibleEndpoints;

public static class Lesson
{
    public static void AddLesson304(this WebApplicationBuilder builder)
    {
        MuseumGuide.Register(builder);
        ChatCompletions.Register(builder);
        Responses.Register(builder);
        SecondAgent.Register(builder);
    }

    public static void MapLesson304(this WebApplication app)
    {
        ChatCompletions.Map(app);
        Responses.Map(app);
        CallWithLibrary.Map(app);
        SecondAgent.Map(app);
    }
}

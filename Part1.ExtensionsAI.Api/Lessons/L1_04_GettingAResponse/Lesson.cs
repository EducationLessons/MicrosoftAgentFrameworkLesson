// Ders 1.4 (IChatClient ile cevap alma): konuşma deposunu kaydeder ve dersin endpoint'lerini /1-04 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse.Conversation;
using Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse.SingleCall;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;

public static class Lesson
{
    public static void AddLesson104(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<ConversationStore>();
    }

    public static void MapLesson104(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-04");

        AskOneQuestion.Map(lesson);
        SystemMessage.Map(lesson);
        TokenUsage.Map(lesson);
        StartConversation.Map(lesson);
        SendMessage.Map(lesson);
    }
}

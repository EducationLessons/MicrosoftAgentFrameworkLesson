// Ders 2.4 (Yanıt ve mesaj türleri): dersin endpoint'lerini /2-04 altında toplar.

using Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes.Messages;
using Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes.Responses;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes;

public static class Lesson
{
    public static void MapLesson204(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-04");

        ResponseDetails.Map(lesson);
        FinishReason.Map(lesson);
        ResponseMessages.Map(lesson);
        MessageRoles.Map(lesson);
        SendAFile.Map(lesson);
        SendAnAddress.Map(lesson);
    }
}

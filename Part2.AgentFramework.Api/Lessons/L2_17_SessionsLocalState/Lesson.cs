// Ders 2.17 (Session'lar ve yerel session durumu): dersin endpoint'lerini /2-17 altında toplar.

using Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.Conversation;
using Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.SavedState;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState;

public static class Lesson
{
    public static void MapLesson217(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-17");

        WithAndWithoutSession.Map(lesson);
        OneSessionPerConversation.Map(lesson);
        StateBag.Map(lesson);
        WhereHistoryLives.Map(lesson);
        SaveAndRestore.Map(lesson);
        ContinueLater.Map(lesson);
        UseSessionStore.Map(lesson);
    }
}

// Ders 2.36 (Group chat ve Magentic): dersin endpoint'lerini /2-36 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_36_GroupChatMagentic;

public static class Lesson
{
    public static void MapLesson236(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-36");

        RoundRobin.Map(lesson);
        StopOnApproval.Map(lesson);
        MagenticTeam.Map(lesson);
        OneAgent.Map(lesson);
    }
}

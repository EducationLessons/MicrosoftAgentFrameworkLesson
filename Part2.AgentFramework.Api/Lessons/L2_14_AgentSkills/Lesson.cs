// Ders 2.14 (Agent Skills): dersin endpoint'lerini /2-14 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_14_AgentSkills;

public static class Lesson
{
    public static void MapLesson214(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-14");

        FileSkill.Map(lesson);
        ReferenceFile.Map(lesson);
        CodeSkill.Map(lesson);
        ScriptApproval.Map(lesson);
    }
}

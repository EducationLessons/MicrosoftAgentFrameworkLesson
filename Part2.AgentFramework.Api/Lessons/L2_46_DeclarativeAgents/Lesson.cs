// Ders 2.46 (YAML ile declarative agent): dersin endpoint'lerini /2-46 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_46_DeclarativeAgents;

public static class Lesson
{
    public static void MapLesson246(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-46");

        LoadFromYaml.Map(lesson);
        SwapDefinition.Map(lesson);
        FunctionTool.Map(lesson);
        OutputSchema.Map(lesson);
        CheckDefinition.Map(lesson);
    }
}

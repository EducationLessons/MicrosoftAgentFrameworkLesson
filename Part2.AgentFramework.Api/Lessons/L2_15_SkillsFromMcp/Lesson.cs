// Ders 2.15 (Bir MCP sunucusundan gelen skill'ler): sunucuya giden HttpClient'ı kaydeder ve endpoint'leri /2-15 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_15_SkillsFromMcp;

public static class Lesson
{
    public static void AddLesson215(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpClient<SkillsMcpServer>();
    }

    public static void MapLesson215(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-15");

        ListSkills.Map(lesson);
        AskTheAgent.Map(lesson);
        ApprovedSkillsOnly.Map(lesson);
        ServerNotReachable.Map(lesson);
    }
}

// Ders 2.47 (Shell tool): çalışma klasörünü ve shell'i kaydeder, dersin endpoint'lerini /2-47 altında toplar.

using Microsoft.Agents.AI.Tools.Shell;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

public static class Lesson
{
    public static void AddLesson247(this WebApplicationBuilder builder)
    {
        // Klasör repo'nun dışındadır: agent'ın komutları kaynak kodun yanında başlamaz.
        string root = builder.Configuration["ShellTool:Root"] ?? Path.Combine(Path.GetTempPath(), "shell-tool-lesson");
        var workspace = new ShellWorkspace(root);
        builder.Services.AddSingleton(workspace);

        // Stateless: her komut yeni bir shell'de çalışır, bu yüzden tek executor bütün istekler için güvenle paylaşılır.
        builder.Services.AddSingleton(_ => new LocalShellExecutor(workspace.CreateOptions()));
    }

    public static void MapLesson247(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-47");

        AskAboutFiles.Map(lesson);
        ApproveCommand.Map(lesson);
        TestTheGuards.Map(lesson);
        LeaveTheFolder.Map(lesson);
        RunInContainer.Map(lesson);
    }
}

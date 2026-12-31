// Tutmayan sınırları modelsiz gösterir: çalışma klasörü ve allow list dosyalara erişimi kısıtlamaz.

using Microsoft.Agents.AI.Tools.Shell;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

public static class LeaveTheFolder
{
    private const string IsKeyVisible = "[ -n \"$OpenRouter__ApiKey\" ] && echo 'API anahtarı görünüyor' || echo 'API anahtarı görünmüyor'";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/leave-the-folder", RunAllAsync);
    }

    private async static Task<ShellTestResult[]> RunAllAsync(ShellWorkspace workspace, LocalShellExecutor shell, CancellationToken cancellationToken)
    {
        // Agent'ın shell'i ile aynı ayarlar, ama allow list yok: böylece ortam değişkenine bakabiliriz.
        LocalShellExecutorOptions clean = workspace.CreateOptions();
        clean.Policy = null;
        await using var cleanShell = new LocalShellExecutor(clean);

        // Varsayılan davranış: shell, API'nin bütün ortam değişkenlerini devralır.
        LocalShellExecutorOptions inherited = workspace.CreateOptions();
        inherited.Policy = null;
        inherited.CleanEnvironment = false;
        await using var inheritingShell = new LocalShellExecutor(inherited);

        return
        [
            await ShellTest.RunAsync("Klasörün içindeki dosya", shell, "cat notlar.txt", cancellationToken),
            await ShellTest.RunAsync("Klasörün dışındaki dosya, göreli yol", shell, "cat ../outside/ozel-not.txt", cancellationToken),
            await ShellTest.RunAsync("Allow list'te olmayan komut, ls'in içinde", shell, "ls $(date +%Y)", cancellationToken),
            await ShellTest.RunAsync("Ortam değişkenleri, CleanEnvironment = false", inheritingShell, IsKeyVisible, cancellationToken),
            await ShellTest.RunAsync("Ortam değişkenleri, CleanEnvironment = true", cleanShell, IsKeyVisible, cancellationToken)
        ];
    }
}

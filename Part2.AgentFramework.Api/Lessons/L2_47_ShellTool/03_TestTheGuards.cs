// Tutan sınırları modelsiz gösterir: onay zorunluluğu, tam shell yolu, allow list, timeout ve çıktı sınırı.

using Microsoft.Agents.AI.Tools.Shell;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

public static class TestTheGuards
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/test-the-guards", RunAllAsync);
    }

    // Burada model yoktur. Komutları biz seçeriz, bu yüzden sonuç her seferinde aynıdır.
    private async static Task<ShellTestResult[]> RunAllAsync(ShellWorkspace workspace, LocalShellExecutor shell, CancellationToken cancellationToken)
    {
        LocalShellExecutorOptions shortTimeout = workspace.CreateOptions();
        shortTimeout.Policy = null;
        shortTimeout.Timeout = TimeSpan.FromSeconds(2);
        await using var impatientShell = new LocalShellExecutor(shortTimeout);

        LocalShellExecutorOptions smallOutput = workspace.CreateOptions();
        smallOutput.MaxOutputBytes = 300;
        await using var quietShell = new LocalShellExecutor(smallOutput);

        return
        [
            new ShellTestResult("Onaysız tool istenirse", "AsAIFunction(requireApproval: false)", Describe(() => shell.AsAIFunction(requireApproval: false))),
            new ShellTestResult("Shell yolu tam değilse", "Shell = \"bash\"", Describe(() => new LocalShellExecutor(new LocalShellExecutorOptions { Shell = "bash" }))),
            await ShellTest.RunAsync("Allow list'te olan komut", shell, "ls", cancellationToken),
            await ShellTest.RunAsync("Allow list'te olmayan komut", shell, "date", cancellationToken),
            await ShellTest.RunAsync("2 saniyelik timeout", impatientShell, "sleep 5", cancellationToken),
            await ShellTest.RunAsync("300 byte'lık çıktı sınırı", quietShell, "cat buyuk.log", cancellationToken)
        ];
    }

    // Kütüphanenin reddettiği bir ayarın hata mesajını döndürür.
    private static string Describe(Func<object> configure)
    {
        try
        {
            return $"Hata yok: {configure().GetType().Name}";
        }
        catch (Exception refused) when (refused is ArgumentException or InvalidOperationException)
        {
            return $"{refused.GetType().Name}: {refused.Message}";
        }
    }
}

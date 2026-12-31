// Aynı komutları bir Docker container'ında çalıştırır: container yalnızca çalışma klasörünü görür.

using Microsoft.Agents.AI.Tools.Shell;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

public static class RunInContainer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/run-in-container", RunAllAsync);
    }

    private async static Task<IResult> RunAllAsync(ShellWorkspace workspace, IConfiguration configuration, CancellationToken cancellationToken)
    {
        // Docker'ın yolu da tam olmalıdır: "docker" yazmak yetmez.
        string docker = configuration["ShellTool:DockerPath"] ?? "/usr/local/bin/docker";
        if (!await DockerShellExecutor.IsAvailableAsync(docker, cancellationToken))
        {
            return Results.Problem($"Docker çalışmıyor ya da '{docker}' yolunda değil.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        // Varsayılanlar: ağ yok, root olmayan kullanıcı, salt okunur dosya sistemi. Klasör /workspace altına salt okunur bağlanır.
        await using var shell = new DockerShellExecutor(docker, new DockerShellExecutorOptions
        {
            ContainerName = "l2-47-shell-tool",
            Mode = ShellMode.Stateless,
            HostWorkdir = workspace.Folder,
            Timeout = TimeSpan.FromSeconds(30)
        });

        ShellTestResult[] tests =
        [
            await ShellTest.RunAsync("Klasörün içindeki dosya", shell, "cat notlar.txt", cancellationToken),
            await ShellTest.RunAsync("Klasörün dışındaki dosya", shell, "cat ../outside/ozel-not.txt", cancellationToken),
            await ShellTest.RunAsync("Komutu çalıştıran kullanıcı", shell, "id", cancellationToken),
            await ShellTest.RunAsync("Dosya yazma", shell, "echo deneme > yeni.txt", cancellationToken)
        ];

        return Results.Ok(tests);
    }
}

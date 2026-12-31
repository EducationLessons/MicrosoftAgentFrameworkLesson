// Bir komutu modelsiz çalıştırır ve modelin tool sonucu olarak göreceği metni döndürür.

using Microsoft.Agents.AI.Tools.Shell;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

internal static class ShellTest
{
    public async static Task<ShellTestResult> RunAsync(string what, ShellExecutor shell, string command, CancellationToken cancellationToken)
    {
        try
        {
            ShellResult result = await shell.RunAsync(command, cancellationToken);

            return new ShellTestResult(what, command, result.FormatForModel());
        }
        catch (ShellCommandRejectedException rejected)
        {
            // Policy komutu reddetti: shell hiç başlamadı.
            return new ShellTestResult(what, command, rejected.Message);
        }
    }
}

public record ShellTestResult(string What, string Command, string Output);

// Tek tool'u shell olan agent'ı tanımlar.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Tools.Shell;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

internal static class FileAgent
{
    public static AIAgent Create(IChatClient chatClient, LocalShellExecutor shell)
    {
        return chatClient
            .AsAIAgent(
                name: "FileHelper",
                instructions: "Çalışma klasöründeki dosyalarla ilgili soruları cevapla. Tahmin etme: run_shell ile dosyalara bak. "
                    + "Yalnızca ls ve cat kullan, her çağrıda tek komut çalıştır. Kısa cevap ver.",
                // AsAIFunction() varsayılan olarak onay ister: tool'un adı run_shell'dir ve bir kişi onaylamadan çalışmaz.
                tools: [shell.AsAIFunction()])
            .WithTelemetry();
    }
}

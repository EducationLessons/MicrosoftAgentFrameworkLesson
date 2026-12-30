// Sandbox'taki bir programın neye ulaşabildiğini ve neye ulaşamadığını gösterir.

using System.Text.Json;
using HyperlightSandbox.Guest.Python;
using Microsoft.Agents.AI.Hyperlight;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_16_CodeAct;

public static class TestTheSandbox
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/test-the-sandbox", RunAllAsync);
    }

    // Burada model yoktur. Kendi küçük programlarımızı çalıştırırız, bu yüzden sonuç her seferinde aynıdır.
    private async static Task<SandboxTest[]> RunAllAsync(CancellationToken cancellationToken)
    {
        var options = HyperlightCodeActProviderOptions.CreateForWasm(PythonGuestModule.GetModulePath());
        options.Tools = RoomTools.Create();
        options.ExecutionTimeout = TimeSpan.FromSeconds(2);

        // Provider'ın modele verdiği execute_code tool'unun aynısı.
        using var executeCode = new HyperlightExecuteCodeFunction(options);

        string[] programs =
        [
            "print(sum(range(1, 101)))",
            "import os; print('OpenRouter__ApiKey' in os.environ)",
            "print(open('/etc/hosts').read())",
            "print(http_get('https://example.com'))",
            "print(call_tool('GetBookedHours', room='Çayır', day='Pazartesi'))",
            "while True: pass"
        ];

        var tests = new List<SandboxTest>();
        foreach (string program in programs)
        {
            object? result = await executeCode.InvokeAsync(new AIFunctionArguments { ["code"] = program }, cancellationToken);
            tests.Add(new SandboxTest(program, JsonElement.Parse($"{result}")));
        }

        return [.. tests];
    }
}

public record SandboxTest(string Program, JsonElement Result);

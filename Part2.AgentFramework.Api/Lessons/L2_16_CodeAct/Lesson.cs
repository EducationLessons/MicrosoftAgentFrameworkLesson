// Ders 2.16 (CodeAct): sandbox'ı kaydeder ve dersin endpoint'lerini /2-16 altında toplar.

using HyperlightSandbox.Guest.Python;
using Microsoft.Agents.AI.Hyperlight;

namespace Part2.AgentFramework.Api.Lessons.L2_16_CodeAct;

public static class Lesson
{
    public static void AddLesson216(this WebApplicationBuilder builder)
    {
        // Tüm uygulama için tek provider: sandbox'ı başlatmak zaman alır, provider onu yeniden kullanır.
        builder.Services.AddSingleton(_ =>
        {
            var options = HyperlightCodeActProviderOptions.CreateForWasm(PythonGuestModule.GetModulePath());
            options.Tools = RoomTools.Create();

            return new HyperlightCodeActProvider(options);
        });
    }

    public static void MapLesson216(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-16");

        AskWithCode.Map(lesson);
        CompareWithToolCalls.Map(lesson);
        TestTheSandbox.Map(lesson);
    }
}

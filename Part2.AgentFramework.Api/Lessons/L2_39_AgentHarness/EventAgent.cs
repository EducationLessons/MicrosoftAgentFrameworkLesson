// Harness agent'ın ortak ayarları ve todo listesini session'dan okuyan yardımcı metot.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

internal static class EventAgent
{
    public const string Instructions =
        "Ekip etkinlikleri düzenliyorsun. Yalnızca tool'larından gelen bilgileri kullan. Türkçe ve kısa yaz. "
        + "Son cevapta tarih, mekân, öğle yemeği, aktivite, toplam tutar ve kullanıcının istediği bütün metinler bulunsun.";

    private const string PlanRule =
        " Plan modunda yalnızca tarih, mekân, öğle yemeği, aktivite ve tutar öner. Kullanıcının istediği metinleri execute modunda yaz.";

    public static HarnessAgentOptions CreateOptions(string mode)
    {
        return new HarnessAgentOptions
        {
            Name = "EventPlanner",
            ChatOptions = new ChatOptions { Instructions = Instructions + PlanRule, Tools = EventTools.All },

            // Model modu talimatlarında okur. Bunun için tool almaz, bu yüzden modu yalnızca kodunuz değiştirebilir.
            AgentModeProviderOptions = new AgentModeProviderOptions
            {
                DefaultMode = mode,
                DisableModeSetTool = true,
                DisableModeGetTool = true
            },

            // Tek bir çalıştırmanın içindeki tool döngüsü için kesin sınır.
            MaximumIterationsPerRequest = 10,

            // Varsayılan olarak açıktır. Bu iş diskte not, skill dosyası ya da web araması gerektirmez.
            DisableFileMemory = true,
            DisableAgentSkillsProvider = true,
            DisableWebSearch = true,

            // Trace'leri zaten WithTelemetry ve ortak chat client yazıyor.
            DisableOpenTelemetry = true
        };
    }

    // Provider agent'a, liste ise session'a aittir.
    public async static Task<Todo[]> GetTodosAsync(AIAgent agent, AgentSession session, CancellationToken cancellationToken)
    {
        IReadOnlyList<TodoItem> items = await agent.GetService<TodoProvider>()!.GetAllTodosAsync(session, cancellationToken);

        return [.. items.Select(item => new Todo(item.Id, item.Title, item.IsComplete))];
    }
}

public record Todo(int Id, string Title, bool Done);

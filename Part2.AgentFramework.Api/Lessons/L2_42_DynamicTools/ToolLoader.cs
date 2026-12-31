// Loader tool'u tanımlar: çalışan function loop'un tool listesine bir grup tool ekler.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_42_DynamicTools;

public static class ToolLoader
{
    // Agent yalnızca bu tool ile başlar.
    public static AITool Tool { get; } = AIFunctionFactory.Create(LoadTools);

    [Description("Bir grup tool'u yükler; yüklenen tool'ları sonra çağırabilirsin. Gruplar: orders (siparişler), products (ürünler), shipping (kargo ve iade), payments (ödemeler), customers (müşteriler).")]
    private static string LoadTools([Description("Grubun adı")] string group)
    {
        if (!StoreTools.Groups.TryGetValue(group, out AITool[]? groupTools))
        {
            return $"'{group}' diye bir grup yok. Gruplar: {string.Join(", ", StoreTools.Groups.Keys)}.";
        }

        // Function loop, o anki çalıştırmanın ChatOptions nesnesini burada tutar.
        IList<AITool> tools = FunctionInvokingChatClient.CurrentContext?.Options?.Tools
            ?? throw new InvalidOperationException("LoadTools yalnızca bir function loop içinde çalışır.");

        // Listeye eklenen tool'lar sonraki model çağrısıyla gönderilir. Aynı tool iki kez eklenmez.
        foreach (AITool tool in groupTools.Where(tool => !tools.Contains(tool)))
        {
            tools.Add(tool);
        }

        return $"Yüklendi: {string.Join(", ", groupTools.Select(tool => tool.Name))}. Artık bunları çağırabilirsin.";
    }
}

// Tool'un sonucunu gösteren HTML sayfasını bir MCP resource'u olarak sunar.

// MCP Apps deneyseldir; bu satır olmadan derleme MCPEXP003 hatasıyla durur.
#pragma warning disable MCPEXP003

using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Nodes;
using ModelContextProtocol.Extensions.Apps;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace L2_45_McpApps.McpServer;

internal sealed class ScheduleUi
{
    // UI resource'larının adresi "ui://" ile başlar.
    public const string Uri = "ui://rooms/schedule";

    // HtmlMimeType, "text/html;profile=mcp-app" değeridir: host bu türü bir MCP App olarak tanır.
    [McpServerResource(UriTemplate = Uri, Name = "room-schedule-ui", MimeType = McpApps.HtmlMimeType)]
    [Description("Bir odanın günlük programını gösteren etkileşimli sayfa.")]
    public static TextResourceContents GetPage()
    {
        // Sayfa hakkında host'a verilen bilgi: etrafına bir çerçeve çiz.
        var ui = new McpUiResourceMeta { PrefersBorder = true };

        return new TextResourceContents
        {
            Uri = Uri,
            MimeType = McpApps.HtmlMimeType,
            Text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Ui", "room-schedule.html")),
            // Host bu bilgiyi okuma sonucunun "_meta.ui" alanında arar.
            Meta = new JsonObject { ["ui"] = JsonSerializer.SerializeToNode(ui, McpApps.SerializerOptions) }
        };
    }
}

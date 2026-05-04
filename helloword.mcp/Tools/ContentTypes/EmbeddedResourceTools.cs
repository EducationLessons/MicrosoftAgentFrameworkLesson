using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Embedded resource content örneği.
/// MCP'de araçlar dosya/veri içeriğini doğrudan yanıt içine gömerek döndürebilir.
///
/// İki kaynak türü vardır:
///   - TextResourceContents  → metin tabanlı kaynaklar (JSON, CSV, kod vb.)
///   - BlobResourceContents  → ikili kaynaklar (PDF, görsel baytları vb.)
/// Her ikisi de EmbeddedResourceBlock.Resource özelliğine atanır.
/// </summary>
internal class EmbeddedResourceTools
{
    [McpServerTool]
    [Description("Örnek bir JSON yapılandırma dosyasını gömülü metin kaynağı olarak döner.")]
    public static EmbeddedResourceBlock GetTextResource()
    {
        const string jsonContent = """
            {
              "app": "MicrosoftAgentFrameworkLesson",
              "version": "1.0.0",
              "features": ["mcp", "agents", "tools"],
              "debug": false
            }
            """;

        // TextResourceContents: metin tabanlı gömülü kaynak
        var textResource = new TextResourceContents
        {
            Uri  = "config://app/settings.json",   // sanal URI — kaynağı tanımlar
            Text = jsonContent,
            MimeType = "application/json"
        };

        return new EmbeddedResourceBlock { Resource = textResource };
    }

    [McpServerTool]
    [Description("İkili (binary) veriyi BlobResourceContents olarak gömülü kaynak biçiminde döner.")]
    public static EmbeddedResourceBlock GetBlobResource()
    {
        // Örnek: küçük bir CSV içeriği bayt olarak (gerçekte PDF/ZIP/görsel olabilir)
        string csvContent = "Ad,Soyad,Puan\nAhmet,Yılmaz,95\nAyşe,Kaya,87\nMehmet,Demir,78\n";
        byte[] csvBytes = System.Text.Encoding.UTF8.GetBytes(csvContent);

        // BlobResourceContents: ikili veri tabanlı gömülü kaynak
        var blobResource = BlobResourceContents.FromBytes(
            csvBytes,
            uri: "data://reports/scores.csv",
            mimeType: "text/csv");

        return new EmbeddedResourceBlock { Resource = blobResource };
    }

    [McpServerTool]
    [Description("İstenen dosya adına göre metin veya ikili kaynak döner. Örn: 'readme' veya 'data'")]
    public static EmbeddedResourceBlock GetResourceByName(
        [Description("Kaynak adı: 'readme' (metin) veya 'data' (ikili)")] string resourceName = "readme")
    {
        if (resourceName.Equals("data", StringComparison.OrdinalIgnoreCase))
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes("ikili örnek içerik\n");
            return new EmbeddedResourceBlock
            {
                Resource = BlobResourceContents.FromBytes(bytes, "data://sample/binary.bin", "application/octet-stream")
            };
        }

        // Varsayılan: metin kaynağı
        return new EmbeddedResourceBlock
        {
            Resource = new TextResourceContents
            {
                Uri      = "docs://readme.md",
                Text     = "# MCP Embedded Resource Örneği\n\nBu kaynak MCP aracı tarafından üretildi.",
                MimeType = "text/markdown"
            }
        };
    }
}

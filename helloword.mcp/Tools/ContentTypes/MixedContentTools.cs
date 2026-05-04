using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Mixed (karma) content örneği.
/// Bir araç IEnumerable&lt;ContentBlock&gt; döndürerek birden fazla içerik bloğunu
/// tek yanıtta birleştirebilir: metin + görsel, metin + gömülü kaynak vb.
/// </summary>
internal class MixedContentTools
{
    [McpServerTool]
    [Description("Bir açıklama metni ve ardından örnek bir PNG görselini karma içerik olarak döner.")]
    public static IEnumerable<ContentBlock> GetTextWithImage()
    {
        // İlk blok: açıklayıcı metin
        yield return new TextContentBlock
        {
            Text = "Aşağıda 1x1 piksellik bir kırmızı PNG görseli bulunmaktadır:"
        };

        // İkinci blok: statik minimal kırmızı PNG (hard-coded geçerli PNG baytları)
        byte[] redPng =
        [
            0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, // PNG imzası
            0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52, // IHDR uzunluk + tip
            0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, // 1x1
            0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53, // bit derinliği, renk tipi
            0xDE, 0x00, 0x00, 0x00, 0x0C, 0x49, 0x44, 0x41, // IDAT uzunluk + tip
            0x54, 0x08, 0xD7, 0x63, 0xF8, 0xCF, 0xC0, 0x00, // sıkıştırılmış kırmızı piksel
            0x00, 0x00, 0x02, 0x00, 0x01, 0xE2, 0x21, 0xBC, // CRC
            0x33, 0x00, 0x00, 0x00, 0x00, 0x49, 0x45, 0x4E, // IEND
            0x44, 0xAE, 0x42, 0x60, 0x82
        ];

        yield return ImageContentBlock.FromBytes(redPng, "image/png");
    }

    [McpServerTool]
    [Description("Bir başlık metni, gömülü JSON kaynağı ve özet metin bloğunu karma olarak döner.")]
    public static IEnumerable<ContentBlock> GetTextWithEmbeddedResource()
    {
        // Blok 1: başlık
        yield return new TextContentBlock { Text = "## Sistem Yapılandırması" };

        // Blok 2: gömülü JSON kaynağı
        var jsonResource = new TextResourceContents
        {
            Uri      = "config://system/info.json",
            Text     = """{ "os": "Windows", "runtime": ".NET 10", "protocol": "MCP" }""",
            MimeType = "application/json"
        };
        yield return new EmbeddedResourceBlock { Resource = jsonResource };

        // Blok 3: özet metin
        yield return new TextContentBlock
        {
            Text = "Yapılandırma başarıyla yüklendi. Üç alan mevcut: os, runtime, protocol."
        };
    }

    [McpServerTool]
    [Description("Adım adım rehber içeriği: her adım ayrı bir TextContentBlock olarak karma yanıtta döner.")]
    public static IEnumerable<ContentBlock> GetStepByStepGuide(
        [Description("Rehber konusu: 'mcp' veya 'aspire'")] string topic = "mcp")
    {
        string[] steps = topic.Equals("aspire", StringComparison.OrdinalIgnoreCase)
            ? ["1. .NET Aspire şablonunu yükleyin.", "2. AppHost projesini oluşturun.", "3. Servisleri kaydedin.", "4. Dashboard ile izleyin."]
            : ["1. McpServerTool sınıfı tanımlayın.", "2. Program.cs'e WithTools<T>() ekleyin.", "3. Stdio transport'u başlatın.", "4. İstemciden aracı çağırın."];

        yield return new TextContentBlock { Text = $"### {topic.ToUpperInvariant()} Kurulum Rehberi\n" };

        foreach (string step in steps)
            yield return new TextContentBlock { Text = step };
    }
}

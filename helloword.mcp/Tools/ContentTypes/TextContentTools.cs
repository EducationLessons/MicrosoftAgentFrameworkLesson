using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Text content örneği: En basit içerik tipi.
/// Araç string veya TextContentBlock döner; SDK string'i otomatik olarak TextContentBlock'a sarar.
/// </summary>
internal class TextContentTools
{
    [McpServerTool]
    [Description("Verilen isme göre bir selamlama mesajı döner (string döndürme).")]
    public static string Greet(string name) => $"Merhaba, {name}! Hoş geldiniz.";

    [McpServerTool]
    [Description("Günün motivasyon sözünü TextContentBlock olarak döner.")]
    public static TextContentBlock GetMotivationalQuote()
    {
        var quotes = new[]
        {
            "Başarı, her gün tekrarlanan küçük çabaların toplamıdır.",
            "Güçlük, sizi kırmak için değil, güçlendirmek için gelir.",
            "Hayal kuruyorsanız, yarı yoldasınız demektir."
        };
        var quote = quotes[Random.Shared.Next(quotes.Length)];

        return new TextContentBlock { Text = $"Günün Sözü: {quote}" };
    }
}

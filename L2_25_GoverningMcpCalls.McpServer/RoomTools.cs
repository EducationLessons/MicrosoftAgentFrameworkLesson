// MCP sunucusunun sunduğu üç tool'u tanımlar. Kuralların hiçbiri burada değildir; hepsi policy.yaml dosyasındadır.

using System.ComponentModel;
using ModelContextProtocol.Server;

namespace L2_25_GoverningMcpCalls.McpServer;

// Örnek basit kalsın diye tool'lar hiçbir şey saklamaz. Gerçek bir uygulamada veritabanı kullanırlar.
internal sealed class RoomTools
{
    [McpServerTool(ReadOnly = true)]
    [Description("Bugün verilen saatte boş olan odaların adlarını döndürür.")]
    public static string[] FindFreeRooms([Description("Başlangıç saati, 0 ile 23 arası")] int hour)
    {
        return hour < 12 ? ["Göl", "Liman"] : ["Orman", "Liman"];
    }

    [McpServerTool]
    [Description("Bugün için bir oda rezerve eder.")]
    public static string BookRoom(
        [Description("Oda adı")] string room,
        [Description("Başlangıç saati, 0 ile 23 arası")] int hour,
        [Description("Kaç saat süreceği")] int hours)
    {
        return $"{room} odası saat {hour}:00 için {hours} saatliğine rezerve edildi.";
    }

    [McpServerTool(Destructive = true)]
    [Description("Bugünkü bütün rezervasyonları iptal eder.")]
    public static string CancelAllBookings()
    {
        return "Bugünkü bütün rezervasyonlar iptal edildi.";
    }
}

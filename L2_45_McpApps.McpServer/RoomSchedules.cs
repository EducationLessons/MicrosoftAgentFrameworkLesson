// Örnek veri: üç toplantı odası ve bugün dolu oldukları saatler.

namespace L2_45_McpApps.McpServer;

internal sealed class RoomSchedules
{
    // Çalışma günü 09:00'da başlar; son toplantı 16:00'da başlar.
    public static readonly int[] Hours = [9, 10, 11, 12, 13, 14, 15, 16];

    private readonly Dictionary<string, int[]> _bookedHours = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Göl"] = [9, 10, 14],
        ["Orman"] = [11, 12, 13, 16],
        ["Liman"] = [15]
    };

    public string[] RoomNames => [.. _bookedHours.Keys];

    // Oda yoksa null döner.
    public int[]? FindBookedHours(string room)
    {
        return _bookedHours.GetValueOrDefault(room);
    }
}

// MCP sunucusunun sunduğu iki tool'u tanımlar.

using System.ComponentModel;
using ModelContextProtocol.Server;

namespace L2_12_BuildMcpServer.McpServer;

// SDK her tool çağrısında bu sınıftan bir nesne oluşturur ve constructor'a servisleri verir.
internal sealed class RoomTools(RoomBookings bookings)
{
    // Client bu tool'u "find_free_rooms" adıyla görür. ReadOnly, tool'un hiçbir şeyi değiştirmediğini bildirir.
    [McpServerTool(ReadOnly = true)]
    [Description("Bugün verilen saatte boş olan ve yeterli koltuğu bulunan odaların adlarını döndürür.")]
    public string[] FindFreeRooms(
        [Description("Kaç kişinin oturacağı")] int people,
        [Description("Başlangıç saati, 0 ile 23 arası")] int hour)
    {
        return [.. bookings.Rooms.Where(room => room.Seats >= people && bookings.IsFree(room, hour)).Select(room => room.Name)];
    }

    [McpServerTool(ReadOnly = true)]
    [Description("Bir odanın ekipmanını döndürür; oda yoksa boş bir liste döndürür.")]
    public string[] GetEquipment([Description("Oda adı")] string room)
    {
        return bookings.Rooms.FirstOrDefault(candidate => candidate.Name.Equals(room, StringComparison.OrdinalIgnoreCase))?.Equipment ?? [];
    }
}

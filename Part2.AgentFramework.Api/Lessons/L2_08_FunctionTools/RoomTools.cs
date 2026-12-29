// Agent'ın toplantı odaları hakkında bilgi almak için kullandığı tool'ları tanımlar.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

// Constructor servisi alır. Model onu hiç görmez.
public class RoomTools(RoomBookings bookings)
{
    // Bir agent'ın kullanabileceği metotları listeler.
    // "this.", metotların bu nesneye ait olduğunu gösterir; Sonar (S2325) onsuz metodu static sanır.
    public IList<AITool> CreateTools() =>
    [
        AIFunctionFactory.Create(this.FindFreeRooms),
        AIFunctionFactory.Create(this.GetEquipment),
        AIFunctionFactory.Create(this.GetFloor)
    ];

    [Description("Bugün verilen saatte boş olan ve yeterli koltuğu bulunan odaların adlarını döndürür.")]
    private string[] FindFreeRooms(
        [Description("Kaç kişinin oturacağı")] int people,
        [Description("Başlangıç saati, 0 ile 23 arası")] int hour)
    {
        return [.. bookings.Rooms.Where(room => room.Seats >= people && bookings.IsFree(room, hour)).Select(room => room.Name)];
    }

    [Description("Bir odanın ekipmanını döndürür; oda yoksa null döndürür.")]
    private string[]? GetEquipment([Description("Oda adı")] string room) => Find(room)?.Equipment;

    [Description("Bir odanın katını döndürür; oda yoksa null döndürür.")]
    private int? GetFloor([Description("Oda adı")] string room) => Find(room)?.Floor;

    private Room? Find(string name)
    {
        return bookings.Rooms.FirstOrDefault(room => room.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

// The constructor gets the service. The model never sees it.
public class RoomTools(RoomBookings bookings)
{
    // Lists the methods that an agent may use.
    public IList<AITool> CreateTools() =>
    [
        AIFunctionFactory.Create(FindFreeRooms),
        AIFunctionFactory.Create(GetEquipment),
        AIFunctionFactory.Create(GetFloor)
    ];

    [Description("Returns the names of the rooms that are free today at the given hour and have enough seats.")]
    private string[] FindFreeRooms(
        [Description("How many people need a seat")] int people,
        [Description("The start hour, from 0 to 23")] int hour)
    {
        return [.. bookings.Rooms.Where(room => room.Seats >= people && bookings.IsFree(room, hour)).Select(room => room.Name)];
    }

    [Description("Returns the equipment of one room, or null when the room does not exist.")]
    private string[]? GetEquipment([Description("The room name")] string room) => Find(room)?.Equipment;

    [Description("Returns the floor of one room, or null when the room does not exist.")]
    private int? GetFloor([Description("The room name")] string room) => Find(room)?.Floor;

    private Room? Find(string name)
    {
        return bookings.Rooms.FirstOrDefault(room => room.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

// The data of the office. In a real app, it comes from a database.
public class RoomBookings
{
    public Room[] Rooms { get; } =
    [
        new("Lake", Seats: 4, Floor: 1, ["screen"]),
        new("Forest", Seats: 8, Floor: 2, ["screen", "whiteboard"]),
        new("Harbor", Seats: 12, Floor: 3, ["screen", "camera", "microphone"])
    ];

    // Today, Forest is taken at 10:00 and Lake at 14:00.
    public bool IsFree(Room room, int hour)
    {
        return (room.Name, hour) is not (("Forest", 10) or ("Lake", 14));
    }
}

public record Room(string Name, int Seats, int Floor, string[] Equipment);

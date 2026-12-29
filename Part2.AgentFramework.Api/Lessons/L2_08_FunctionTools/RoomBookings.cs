// Örnek toplantı odalarını ve bugünkü dolu saatlerini içerir.

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

// Ofisin verileri. Gerçek bir uygulamada veritabanından gelir.
public class RoomBookings
{
    public Room[] Rooms { get; } =
    [
        new("Göl", Seats: 4, Floor: 1, ["ekran"]),
        new("Orman", Seats: 8, Floor: 2, ["ekran", "beyaz tahta"]),
        new("Liman", Seats: 12, Floor: 3, ["ekran", "kamera", "mikrofon"])
    ];

    // Bugün Orman 10:00'da, Göl ise 14:00'te dolu.
    private readonly (string Room, int Hour)[] _booked = [("Orman", 10), ("Göl", 14)];

    public bool IsFree(Room room, int hour)
    {
        return !_booked.Contains((room.Name, hour));
    }
}

public record Room(string Name, int Seats, int Floor, string[] Equipment);

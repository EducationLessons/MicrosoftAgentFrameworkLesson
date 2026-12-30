// Örnek toplantı odalarını ve bugünkü dolu saatlerini içerir.

namespace L2_12_BuildMcpServer.McpServer;

// Sunucunun verileri. Gerçek bir uygulamada veritabanından gelir.
internal sealed class RoomBookings
{
    public Room[] Rooms { get; } =
    [
        new("Göl", Seats: 4, ["ekran"]),
        new("Orman", Seats: 8, ["ekran", "beyaz tahta"]),
        new("Liman", Seats: 12, ["ekran", "kamera", "mikrofon"])
    ];

    // Bugün Orman 10:00'da, Göl ise 14:00'te dolu.
    private readonly (string Room, int Hour)[] _booked = [("Orman", 10), ("Göl", 14)];

    public bool IsFree(Room room, int hour)
    {
        return !_booked.Contains((room.Name, hour));
    }
}

internal sealed record Room(string Name, int Seats, string[] Equipment);

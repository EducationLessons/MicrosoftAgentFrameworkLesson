// Örnek toplantı odalarını, kurallarını ve bugünkü rezervasyonları içerir.

namespace L2_43_McpBeyondTools.McpServer;

// Sunucunun verileri. Gerçek bir uygulamada veritabanından gelir.
internal sealed class Rooms
{
    public Room[] All { get; } =
    [
        new("Göl", Seats: 4, "Sessiz odadır: telefon görüşmesi yapılmaz. En fazla 1 saat ayrılabilir."),
        new("Orman", Seats: 8, "Yiyecek getirilmez. Toplantıdan sonra beyaz tahta silinir."),
        new("Liman", Seats: 12, "Yalnızca 6 ve daha fazla kişi için ayrılır. Kamera toplantıdan sonra kapatılır.")
    ];

    // Bugün Orman 10:00'da dolu. Yeni rezervasyonlar da buraya eklenir ve sunucu durunca silinir.
    private readonly HashSet<(string Room, int Hour)> _booked = [("Orman", 10)];

    public Room? Find(string name)
    {
        return All.FirstOrDefault(room => room.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public bool IsFree(Room room, int hour)
    {
        return !_booked.Contains((room.Name, hour));
    }

    public void Book(Room room, int hour)
    {
        _booked.Add((room.Name, hour));
    }
}

internal sealed record Room(string Name, int Seats, string Rules);

// Toplantı odaları hakkında bilgi veren iki tool'u ve örnek verileri tanımlar.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_16_CodeAct;

// Normal .NET metotları. Sandbox'taki bir program çağırdığında da bu uygulamada çalışırlar.
internal static class RoomTools
{
    private readonly static Room[] Rooms =
    [
        new("Göl", Seats: 4, PricePerHour: 10),
        new("Çayır", Seats: 6, PricePerHour: 15),
        new("Orman", Seats: 8, PricePerHour: 20),
        new("Kanyon", Seats: 10, PricePerHour: 25),
        new("Liman", Seats: 12, PricePerHour: 35)
    ];

    // Bu haftanın toplantıları. Gerçek bir uygulamada veritabanından gelir.
    private readonly static Booking[] Bookings =
    [
        new("Çayır", "Pazartesi", [9, 10]),
        new("Göl", "Salı", [10]),
        new("Çayır", "Çarşamba", [11]),
        new("Orman", "Çarşamba", [10, 11]),
        new("Çayır", "Perşembe", [14, 15]),
        new("Çayır", "Cuma", [10, 11]),
        new("Orman", "Cuma", [11, 12]),
        new("Kanyon", "Cuma", [8, 9])
    ];

    public static AIFunction[] Create() =>
    [
        AIFunctionFactory.Create(ListRooms),
        AIFunctionFactory.Create(GetBookedHours)
    ];

    [Description("Tüm toplantı odalarını döndürür: name, seats ve pricePerHour (euro) alanları olan nesnelerin listesi. Parametre almaz.")]
    private static Room[] ListRooms() => Rooms;

    // Program yazan model yalnızca bu metni görür. Bu yüzden metin, parametreleri de adlarıyla anlatır.
    [Description("Bir odanın bir gündeki dolu saatlerini 0 ile 23 arası sayıların listesi olarak döndürür. Parametreler: room (oda adı), day (Pazartesi, Salı, Çarşamba, Perşembe ya da Cuma).")]
    private static int[] GetBookedHours(string room, string day)
    {
        return [.. Bookings.Where(booking => booking.Room == room && booking.Day == day).SelectMany(booking => booking.Hours)];
    }
}

internal sealed record Room(string Name, int Seats, int PricePerHour);

internal sealed record Booking(string Room, string Day, int[] Hours);

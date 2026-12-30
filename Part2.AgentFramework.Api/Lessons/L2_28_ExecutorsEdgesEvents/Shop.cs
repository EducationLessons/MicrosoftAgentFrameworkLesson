// Dersin örneklerinin ortak verileri ve mesaj türleri.

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents;

// Küçük bir online mağaza. Gerçek bir uygulamada siparişler veritabanından gelir.
public static class Shop
{
    private readonly static Order[] Orders =
    [
        new(1042, "Masa lambası", Price: 45, DaysSinceDelivery: 5),
        new(1043, "Kulaklık", Price: 120, DaysSinceDelivery: 41),
        new(1044, "Çalışma masası", Price: 480, DaysSinceDelivery: 3)
    ];

    public static Order? FindOrder(int orderId)
    {
        return Orders.FirstOrDefault(order => order.Id == orderId);
    }

    public static IResult OrderNotFound(int orderId)
    {
        return Results.Problem($"{orderId} numaralı sipariş bulunamadı.", statusCode: StatusCodes.Status404NotFound);
    }
}

public record Order(int Id, string Product, decimal Price, int DaysSinceDelivery);

public record Refund(int OrderId, decimal Amount);

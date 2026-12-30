// Dersin örneklerinin ortak verileri ve iade kuralı.

namespace Part2.AgentFramework.Api.Lessons.L2_30_AgentsInWorkflows;

// Küçük bir online mağaza. Gerçek bir uygulamada siparişler veritabanından gelir.
public static class Shop
{
    private const int RefundDays = 30;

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

    public static string CheckRefund(Order order)
    {
        return order.DaysSinceDelivery <= RefundDays
            ? $"İade onaylandı: {order.Product}, {order.Price} EUR."
            : $"İade reddedildi: {order.Product}, teslimatın üzerinden {RefundDays} günden fazla geçmiş.";
    }

    public static IResult OrderNotFound(int orderId)
    {
        return Results.Problem($"{orderId} numaralı sipariş bulunamadı.", statusCode: StatusCodes.Status404NotFound);
    }
}

public record Order(int Id, string Product, decimal Price, int DaysSinceDelivery);

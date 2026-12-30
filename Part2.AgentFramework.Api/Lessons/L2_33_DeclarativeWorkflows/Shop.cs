// Mağazanın siparişleri ve YAML dosyalarının çağırdığı C# fonksiyonu.

using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_33_DeclarativeWorkflows;

// Küçük bir online mağaza. Gerçek bir uygulamada siparişler veritabanından gelir.
public static class Shop
{
    private readonly static Order[] Orders =
    [
        new(1042, "Masa lambası", Price: 45, DaysSinceDelivery: 5),
        new(1043, "Kulaklık", Price: 120, DaysSinceDelivery: 41),
        new(1044, "Çalışma masası", Price: 480, DaysSinceDelivery: 3)
    ];

    [Description("Bir siparişi numarasıyla bulur; sipariş yoksa null döndürür.")]
    public static Order? FindOrder(int orderId)
    {
        return Orders.FirstOrDefault(order => order.Id == orderId);
    }
}

public record Order(int Id, string Product, decimal Price, int DaysSinceDelivery);

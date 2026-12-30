// Dört örneğin de kullandığı veriler ve iki adım: siparişi bul, iade kuralını kontrol et.

using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows;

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

    [Description("Bir siparişi numarasıyla bulur; sipariş yoksa null döndürür.")]
    public static Order? FindOrder(int orderId)
    {
        return Orders.FirstOrDefault(order => order.Id == orderId);
    }

    [Description("İade kuralını kontrol eder ve kararı döndürür.")]
    public static RefundDecision CheckRefund([Description("Teslimattan bu yana geçen gün sayısı")] int daysSinceDelivery)
    {
        return daysSinceDelivery <= RefundDays
            ? new RefundDecision(Approved: true, $"Teslimattan sonraki {RefundDays} gün içinde.")
            : new RefundDecision(Approved: false, $"Teslimatın üzerinden {RefundDays} günden fazla geçmiş.");
    }
}

public record Order(int Id, string Product, decimal Price, int DaysSinceDelivery);

public record RefundDecision(bool Approved, string Reason);

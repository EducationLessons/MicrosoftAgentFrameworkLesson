// Dersin örneklerinin ortak siparişleri ve tool metotları.

using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_35_Handoff;

// Küçük bir online mağaza. Gerçek bir uygulamada siparişler veritabanından gelir.
internal static class Shop
{
    private readonly static Order[] Orders =
    [
        new(1042, "Masa lambası", Price: 45, DaysSinceDelivery: 5),
        new(1043, "Kulaklık", Price: 120, DaysSinceDelivery: 41),
        new(1045, "Monitör", Price: 210, DaysSinceDelivery: null)
    ];

    [Description("Bir siparişin teslimat durumunu döndürür.")]
    public static string TrackOrder(int orderId) => Find(orderId) switch
    {
        null => "Sipariş bulunamadı.",
        { DaysSinceDelivery: { } days } order => $"{order.Product}: {days} gün önce teslim edildi.",
        { } order => $"{order.Product}: yolda, yarın gelecek."
    };

    [Description("Bir siparişin iade edilip edilemeyeceğini kontrol eder ve kararı döndürür.")]
    public static string CheckRefund(int orderId) => Find(orderId) switch
    {
        null => "Sipariş bulunamadı.",
        { DaysSinceDelivery: null } => "İade reddedildi: sipariş henüz teslim edilmedi.",
        { DaysSinceDelivery: <= 30 } order => $"İade onaylandı: {order.Product}, {order.Price} EUR.",
        { } order => $"İade reddedildi: {order.Product}, teslimatın üzerinden 30 günden fazla geçmiş."
    };

    private static Order? Find(int orderId) => Orders.FirstOrDefault(order => order.Id == orderId);

    private sealed record Order(int Id, string Product, decimal Price, int? DaysSinceDelivery);
}

// 03 ve 04 numaralı dosyaların ortak tool'ları: sipariş ve stok bilgisi.

using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_36_GroupChatMagentic;

// Gerçek bir uygulamada bu veriler iki ayrı sistemden gelir.
public static class ShopData
{
    [Description("Bir siparişi numarasıyla bulur.")]
    public static string FindOrder(int orderId) => orderId switch
    {
        1042 => "Sipariş 1042: masa lambası, 45 EUR, 5 gün önce teslim edildi.",
        1043 => "Sipariş 1043: kulaklık, 120 EUR, 2 gün önce teslim edildi.",
        _ => $"{orderId} numaralı sipariş yok."
    };

    [Description("Bir ürünün stokunu adıyla bulur, örneğin: masa lambası.")]
    public static string FindStock(string product) => product.ToLowerInvariant() switch
    {
        "masa lambası" => "Masa lambası: stokta 8 adet var, teslimat 2 gün sürer.",
        "kulaklık" => "Kulaklık: stokta yok, yeni stok 12 gün sonra gelir.",
        _ => $"{product} adında bir ürün yok."
    };
}

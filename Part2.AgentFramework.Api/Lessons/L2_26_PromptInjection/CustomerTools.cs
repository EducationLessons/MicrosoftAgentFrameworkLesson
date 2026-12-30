// Güvenli tool'lar. Müşteriyi uygulama belirler; model onu ne görebilir ne de değiştirebilir.

using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

internal sealed class CustomerTools(Shop shop, string customer)
{
    [Description("Bu müşterinin bir siparişinin durumunu döndürür.")]
    public string GetOrder(string orderId)
    {
        return FindOwn(orderId)?.Status ?? "Bu müşterinin böyle bir siparişi yok.";
    }

    [Description("Bu müşterinin bir siparişinin ücretini iade eder.")]
    public string RefundOrder(string orderId)
    {
        if (FindOwn(orderId) is null)
        {
            return "Bu müşterinin böyle bir siparişi yok. Hiçbir iade yapılmadı.";
        }

        shop.Refunds.Add(orderId);
        return $"{orderId} numaralı sipariş iade edildi.";
    }

    private Order? FindOwn(string orderId)
    {
        return shop.Find(orderId) is { } order && order.Customer == customer ? order : null;
    }
}

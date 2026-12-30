// Agent'ın tool'u: bir çiçek siparişinin teslimat durumunu döndürür. F-102 yavaştır, F-103 hata verir; böylece trace'lerde aranacak bir şey olur.

using System.ComponentModel;

namespace Part3.Publish.Api.Lessons.L3_08_Observability;

public partial class FlowerOrders(ILogger<FlowerOrders> logger)
{
    [Description("Bir çiçek siparişinin teslimat durumunu döndürür.")]
    public async Task<string> GetDelivery(
        [Description("Sipariş numarası, örneğin F-101")] string orderNumber, CancellationToken cancellationToken)
    {
        LogAskingCourier(orderNumber);

        switch (orderNumber)
        {
            case "F-101":
                return "Dağıtıma çıktı, bugün 14:00'ten önce teslim edilecek.";
            case "F-102":
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
                return "Dün 16:20'de teslim edildi.";
            case "F-103":
                throw new InvalidOperationException("Kurye sistemi cevap vermiyor.");
            default:
                return "Bu numarayla bir sipariş yok.";
        }
    }

    [LoggerMessage(LogLevel.Information, "Kurye sistemine {OrderNumber} siparişi soruluyor")]
    private partial void LogAskingCourier(string orderNumber);
}

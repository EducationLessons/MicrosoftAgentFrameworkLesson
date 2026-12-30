// Dersin agent'ı. Yanında onay verecek kimse yoktur, bu yüzden tek tool'u yalnızca okur.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

internal static class ComplaintAgent
{
    public static AIAgent Create(IChatClient chatClient, int orderNumber)
    {
        // Model bu tool'a parametre veremez, bu yüzden başka bir müşterinin siparişini isteyemez.
        // CancellationToken'ı framework doldurur, model onu görmez.
        AIFunction getOrder = AIFunctionFactory.Create(
            (CancellationToken cancellationToken) => ReadOrderAsync(orderNumber, cancellationToken),
            name: "get_order",
            description: "Şikâyetin ait olduğu siparişi okur.");

        return chatClient
            .AsAIAgent(
                name: "ComplaintAgent",
                instructions: "Destek ekibi için müşteri şikâyetlerini inceliyorsun. Önce siparişi oku. "
                    + "Sonra iki kısa cümle yaz: sorun ne ve ekip ne yapmalı. Müşteriye hiçbir şey vaat etme.",
                tools: [getOrder])
            .WithTelemetry();
    }

    private async static Task<string> ReadOrderAsync(int orderNumber, CancellationToken cancellationToken)
    {
        // Yavaş bir sipariş sisteminin yerini tutar. Böylece işlerin sırasını izleyebilirsiniz.
        await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

        return orderNumber switch
        {
            1001 => "1001: kahve makinesi, 9 gün önce kargoya verildi, teslim edilmedi",
            1002 => "1002: masa lambası, dün teslim edildi, 2 yıl garanti",
            1003 => "1003: iki kitap, bir kitap teslim edildi, diğeri stokta yok",
            1004 => "1004: kulaklık, 40 gün önce teslim edildi, iade süresi 30 gün",
            _ => $"{orderNumber}: böyle bir sipariş yok"
        };
    }
}

// Bir tool'un, modelin görmediği bir parametreyle dependency injection servislerine nasıl ulaştığını gösterir.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.DataAccess;

public static class ServicesInTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/services-in-tool", AskAsync).RequireAuthorization();
    }

    private async static Task<ServicesInToolResponse> AskAsync(string question, IServiceProvider requestServices, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIFunction findMyOrder = AIFunctionFactory.Create(FindMyOrder);

        // Build(requestServices), tool'un hangi servisleri alacağını belirler: bu HTTP isteğinin servislerini.
        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build(requestServices);
        ChatResponse response = await toolClient.GetResponseAsync(question, new ChatOptions { Tools = [findMyOrder] }, cancellationToken);

        return new ServicesInToolResponse(findMyOrder.JsonSchema, ToolSteps.Read(response), response.Text);
    }

    // orderNumber değerini model doldurur. services değerini kütüphane doldurur ve model bu parametreyi hiç görmez.
    [Description("Oturum açmış müşterinin bir siparişini bulur. Müşterinin böyle bir siparişi yoksa null döndürür.")]
    private static Order? FindMyOrder([Description("Sipariş numarası, örneğin 1001")] int orderNumber, IServiceProvider services)
    {
        var customer = services.GetRequiredService<CurrentCustomer>();
        var store = services.GetRequiredService<OrderStore>();

        // Sipariş numarasını model seçti, bu yüzden yalnızca bu müşterinin siparişlerinde ara.
        return store.GetOrders(customer.Id).FirstOrDefault(order => order.Number == orderNumber);
    }
}

public record ServicesInToolResponse(object ToolSchema, string[] ToolSteps, string Answer);

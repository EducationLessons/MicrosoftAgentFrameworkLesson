// Müşterilerin örnek siparişlerini bellekte tutar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.DataAccess;

public class OrderStore
{
    private readonly Dictionary<string, Order[]> _orders = new()
    {
        ["C001"] = [new Order(1001, "Masa lambası"), new Order(1002, "Defter")],
        ["C002"] = [new Order(2001, "Tansiyon aleti")]
    };

    public Order[] GetOrders(string customerId)
    {
        return _orders.GetValueOrDefault(customerId, []);
    }
}

public record Order(int Number, string Product);

public record OrdersResponse(string SignedInCustomer, string[] ToolSteps, string Answer);

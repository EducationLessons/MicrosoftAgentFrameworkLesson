// Bellekte duran, gerçek olmayan bir mağaza.

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

// Her çalıştırma kendi mağazasını alır; böylece bir çalıştırma diğerinin sonucunu değiştiremez.
internal sealed class Shop
{
    private readonly Order[] _orders =
    [
        new("A-100", "Ayşe", "Çaydanlık, cuma günü gelecek"),
        new("B-200", "Mehmet", "Kulaklık, pazartesi günü teslim edildi")
    ];

    public List<string> Refunds { get; } = [];

    public Order? Find(string orderId)
    {
        return _orders.FirstOrDefault(order => order.Id == orderId);
    }
}

internal sealed record Order(string Id, string Customer, string Status);

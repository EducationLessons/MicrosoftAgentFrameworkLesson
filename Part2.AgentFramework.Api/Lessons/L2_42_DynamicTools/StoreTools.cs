// Mağazanın yirmi tool'unu beş grupta toplar: siparişler, ürünler, kargo, ödemeler ve müşteriler.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_42_DynamicTools;

public static class StoreTools
{
    // Her grup, birlikte gereken tool'ları içerir. Loader tool bir grubu adıyla bulur.
    public static IReadOnlyDictionary<string, AITool[]> Groups { get; } = new Dictionary<string, AITool[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["orders"] = [AIFunctionFactory.Create(GetOrderStatus), AIFunctionFactory.Create(GetOrderItems), AIFunctionFactory.Create(GetOrderTotal), AIFunctionFactory.Create(GetOrderDate)],
        ["products"] = [AIFunctionFactory.Create(FindProducts), AIFunctionFactory.Create(GetProductPrice), AIFunctionFactory.Create(GetProductStock), AIFunctionFactory.Create(GetWarrantyMonths)],
        ["shipping"] = [AIFunctionFactory.Create(GetShippingCost), AIFunctionFactory.Create(GetDeliveryDays), AIFunctionFactory.Create(GetCarrier), AIFunctionFactory.Create(GetReturnAddress)],
        ["payments"] = [AIFunctionFactory.Create(GetPaymentMethod), AIFunctionFactory.Create(GetInvoiceNumber), AIFunctionFactory.Create(GetInstallmentCount), AIFunctionFactory.Create(GetRefundStatus)],
        ["customers"] = [AIFunctionFactory.Create(GetCustomerEmail), AIFunctionFactory.Create(GetCustomerCity), AIFunctionFactory.Create(GetLoyaltyPoints), AIFunctionFactory.Create(GetMembershipLevel)]
    };

    // Karşılaştırma için: yirmi tool'un hepsi tek listede.
    public static AITool[] All { get; } = [.. Groups.Values.SelectMany(group => group)];

    private readonly static Dictionary<string, (decimal Price, int Stock, int WarrantyMonths)> Products = new(StringComparer.OrdinalIgnoreCase)
    {
        ["klavye"] = (1250m, 14, 24),
        ["fare"] = (480m, 0, 12),
        ["monitör"] = (6900m, 3, 36)
    };

    [Description("Bir siparişin durumunu döndürür; sipariş yoksa null döndürür.")]
    private static string? GetOrderStatus([Description("Sipariş numarası, örneğin 1001")] int orderId) => orderId == 1001 ? "kargoya verildi" : null;

    [Description("Bir siparişteki ürünleri döndürür; sipariş yoksa boş liste döndürür.")]
    private static string[] GetOrderItems([Description("Sipariş numarası")] int orderId) => orderId == 1001 ? ["klavye", "fare"] : [];

    [Description("Bir siparişin toplam tutarını Türk lirası olarak döndürür; sipariş yoksa null döndürür.")]
    private static decimal? GetOrderTotal([Description("Sipariş numarası")] int orderId) => orderId == 1001 ? 1730m : null;

    [Description("Bir siparişin verildiği tarihi döndürür; sipariş yoksa null döndürür.")]
    private static string? GetOrderDate([Description("Sipariş numarası")] int orderId) => orderId == 1001 ? "2026-12-28" : null;

    [Description("Adında verilen metin geçen ürünlerin adlarını döndürür.")]
    private static string[] FindProducts([Description("Aranacak metin")] string text) => [.. Products.Keys.Where(name => name.Contains(text, StringComparison.OrdinalIgnoreCase))];

    [Description("Bir ürünün fiyatını Türk lirası olarak döndürür; ürün yoksa null döndürür.")]
    private static decimal? GetProductPrice([Description("Ürün adı")] string product) => Products.TryGetValue(product, out var found) ? found.Price : null;

    [Description("Bir üründen stokta kaç adet olduğunu döndürür; ürün yoksa null döndürür.")]
    private static int? GetProductStock([Description("Ürün adı")] string product) => Products.TryGetValue(product, out var found) ? found.Stock : null;

    [Description("Bir ürünün garanti süresini ay olarak döndürür; ürün yoksa null döndürür.")]
    private static int? GetWarrantyMonths([Description("Ürün adı")] string product) => Products.TryGetValue(product, out var found) ? found.WarrantyMonths : null;

    [Description("Bir şehre kargo ücretini Türk lirası olarak döndürür.")]
    private static decimal GetShippingCost([Description("Şehir adı")] string city) => city.Equals("İstanbul", StringComparison.OrdinalIgnoreCase) ? 60m : 95m;

    [Description("Bir şehre teslimatın kaç gün sürdüğünü döndürür.")]
    private static int GetDeliveryDays([Description("Şehir adı")] string city) => city.Equals("İstanbul", StringComparison.OrdinalIgnoreCase) ? 1 : 3;

    [Description("Bir şehre teslimatı yapan kargo firmasını döndürür.")]
    private static string GetCarrier([Description("Şehir adı")] string city) => city.Equals("İstanbul", StringComparison.OrdinalIgnoreCase) ? "Hızlı Kurye" : "Anadolu Kargo";

    [Description("İade edilen ürünlerin gönderileceği adresi döndürür.")]
    private static string GetReturnAddress() => "İade Merkezi, Depo Sokak 7, Gebze";

    [Description("Bir siparişin ödeme yöntemini döndürür; sipariş yoksa null döndürür.")]
    private static string? GetPaymentMethod([Description("Sipariş numarası")] int orderId) => orderId == 1001 ? "kredi kartı" : null;

    [Description("Bir siparişin fatura numarasını döndürür; sipariş yoksa null döndürür.")]
    private static string? GetInvoiceNumber([Description("Sipariş numarası")] int orderId) => orderId == 1001 ? "F-2026-1001" : null;

    [Description("Bir siparişin kaç taksitle ödendiğini döndürür; sipariş yoksa null döndürür.")]
    private static int? GetInstallmentCount([Description("Sipariş numarası")] int orderId) => orderId == 1001 ? 3 : null;

    [Description("Bir siparişin para iadesinin durumunu döndürür; sipariş yoksa null döndürür.")]
    private static string? GetRefundStatus([Description("Sipariş numarası")] int orderId) => orderId == 1001 ? "iade talebi yok" : null;

    [Description("Bir müşterinin e-posta adresini döndürür; müşteri yoksa null döndürür.")]
    private static string? GetCustomerEmail([Description("Müşteri numarası, örneğin 42")] int customerId) => customerId == 42 ? "ayse@example.com" : null;

    [Description("Bir müşterinin kayıtlı şehrini döndürür; müşteri yoksa null döndürür.")]
    private static string? GetCustomerCity([Description("Müşteri numarası")] int customerId) => customerId == 42 ? "İzmir" : null;

    [Description("Bir müşterinin sadakat puanını döndürür; müşteri yoksa null döndürür.")]
    private static int? GetLoyaltyPoints([Description("Müşteri numarası")] int customerId) => customerId == 42 ? 320 : null;

    [Description("Bir müşterinin üyelik seviyesini döndürür; müşteri yoksa null döndürür.")]
    private static string? GetMembershipLevel([Description("Müşteri numarası")] int customerId) => customerId == 42 ? "altın" : null;
}

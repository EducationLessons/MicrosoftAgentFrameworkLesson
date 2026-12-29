// Modelin bir kitabın fiyatını öğrenmek için isteyebileceği tool'u tanımlar.

using System.ComponentModel;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Basics;

public static class BookPriceTool
{
    private readonly static Dictionary<string, decimal> Prices = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Clean Code"] = 35.99m,
        ["Refactoring"] = 38.00m,
        ["Design Patterns"] = 49.99m
    };

    // Model metot adını, parametre adını ve her iki açıklamayı da okur.
    [Description("Bir kitabın ABD doları cinsinden fiyatını döndürür; mağaza kitabı satmıyorsa null döndürür.")]
    public static decimal? GetBookPrice([Description("Kitabın adı")] string title)
    {
        return Prices.TryGetValue(title, out decimal price) ? price : null;
    }
}

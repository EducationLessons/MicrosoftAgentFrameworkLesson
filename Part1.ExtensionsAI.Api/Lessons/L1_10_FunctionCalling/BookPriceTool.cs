using System.ComponentModel;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class BookPriceTool
{
    private static readonly Dictionary<string, decimal> Prices = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Clean Code"] = 35.99m,
        ["Refactoring"] = 38.00m,
        ["Design Patterns"] = 49.99m
    };

    // The model reads the method name, the parameter name and both descriptions.
    [Description("Returns the price of a book in US dollars, or null when the shop does not sell the book.")]
    public static decimal? GetBookPrice([Description("The title of the book")] string title)
    {
        return Prices.TryGetValue(title, out decimal price) ? price : null;
    }
}

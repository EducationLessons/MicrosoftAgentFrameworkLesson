using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

/// <summary>
/// Demonstrates a MIXED resource type: both direct and template resources in one class.
///
/// Key points:
/// - Combining fixed-URI resources (catalog-level) with template resources (item-level)
///   in the same class groups related data under one logical namespace.
/// - Template parameters can be anywhere in the URI path, including the last segment.
/// - Throwing McpException with a descriptive message is the idiomatic way to signal
///   that a requested resource does not exist.
/// </summary>
[McpServerResourceType]
internal class ProductCatalogResources
{
    private record Product(string Sku, string Name, string Category, double Price, int Stock);

    private static readonly Dictionary<string, Product> Products = new()
    {
        ["LAPTOP-PRO"]  = new("LAPTOP-PRO",  "Pro Laptop 15",     "Electronics", 1299.99, 42),
        ["MOUSE-WL"]    = new("MOUSE-WL",    "Wireless Mouse",    "Peripherals",   39.99, 200),
        ["DESK-STAND"]  = new("DESK-STAND",  "Adjustable Stand",  "Furniture",     89.99,  75),
        ["MONITOR-27"]  = new("MONITOR-27",  "4K Monitor 27-in",  "Electronics",  499.99,  18),
        ["KEYBOARD-MK"] = new("KEYBOARD-MK", "Mechanical KB",     "Peripherals",   89.99, 130),
    };

    // ── Direct resource: full catalog ─────────────────────────────────────────

    [McpServerResource(UriTemplate = "catalog://products", Name = "Full Product Catalog", MimeType = "application/json")]
    [Description("Returns every product in the catalog.")]
    public static string GetCatalog() =>
        JsonSerializer.Serialize(Products.Values, new JsonSerializerOptions { WriteIndented = true });

    // ── Direct resource: distinct category names ──────────────────────────────

    [McpServerResource(UriTemplate = "catalog://categories", Name = "Category List", MimeType = "application/json")]
    [Description("Returns the list of distinct product categories.")]
    public static string GetCategories() =>
        JsonSerializer.Serialize(
            Products.Values.Select(p => p.Category).Distinct().Order(),
            new JsonSerializerOptions { WriteIndented = true });

    // ── Template resource: single product by SKU ──────────────────────────────
    // URI template: catalog://products/{sku}
    // Example URIs: catalog://products/LAPTOP-PRO  catalog://products/MOUSE-WL

    [McpServerResource(UriTemplate = "catalog://products/{sku}", Name = "Product Detail")]
    [Description("Returns details of a single product by SKU (try: LAPTOP-PRO, MOUSE-WL, DESK-STAND, MONITOR-27, KEYBOARD-MK).")]
    public static TextResourceContents GetProduct(string sku)
    {
        if (!Products.TryGetValue(sku.ToUpperInvariant(), out var product))
            throw new McpException($"Product not found: '{sku}'. Available SKUs: {string.Join(", ", Products.Keys)}");

        return new TextResourceContents
        {
            Uri = $"catalog://products/{sku}",
            MimeType = "application/json",
            Text = JsonSerializer.Serialize(product, new JsonSerializerOptions { WriteIndented = true })
        };
    }

    // ── Template resource: products filtered by category ──────────────────────
    // URI template: catalog://categories/{category}/products
    // Example URIs: catalog://categories/Electronics/products

    [McpServerResource(UriTemplate = "catalog://categories/{category}/products", Name = "Products by Category")]
    [Description("Returns all products in a category (try: Electronics, Peripherals, Furniture).")]
    public static TextResourceContents GetByCategory(string category)
    {
        var matches = Products.Values
            .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matches.Count == 0)
            throw new McpException($"No products in category '{category}'. Available categories: Electronics, Peripherals, Furniture.");

        return new TextResourceContents
        {
            Uri = $"catalog://categories/{category}/products",
            MimeType = "application/json",
            Text = JsonSerializer.Serialize(matches, new JsonSerializerOptions { WriteIndented = true })
        };
    }
}

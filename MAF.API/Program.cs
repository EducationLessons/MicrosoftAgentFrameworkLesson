using MAF.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// EF Core InMemory: Product ve ChatMessage verileri burada tutulur.
builder.Services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("AppDb"));

var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
             ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

// UseFunctionInvocation: model, ürün verisine ihtiyaç duyduğunda
// tool fonksiyonunu otomatik olarak çağırır.
builder.Services.AddChatClient(
        new OpenAIClient(apiKey).GetChatClient("gpt-4o-mini").AsIChatClient())
    .UseFunctionInvocation();

var app = builder.Build();

// Seed: örnek ürün verileri
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Kablosuz Mouse", Category = "Elektronik", Price = 450m, Stock = 120 },
            new Product { Name = "Mekanik Klavye", Category = "Elektronik", Price = 1850m, Stock = 35 },
            new Product { Name = "27\" Monitör", Category = "Elektronik", Price = 7500m, Stock = 12 },
            new Product { Name = "Ofis Sandalyesi", Category = "Mobilya", Price = 5200m, Stock = 8 },
            new Product { Name = "Çalışma Masası", Category = "Mobilya", Price = 3900m, Stock = 15 });
        db.SaveChanges();
    }
}

app.MapGet("/chat", async (string message, string? sessionId, IChatClient chatClient, AppDbContext db) =>
{
    sessionId ??= Guid.NewGuid().ToString("N");

    // Model, ürünlerle ilgili sorularda bu tool'u çağırarak güncel veriyi alır.
    var getProductsTool = AIFunctionFactory.Create(
        () => db.Products
            .Select(p => new { p.Id, p.Name, p.Category, p.Price, p.Stock })
            .ToList(),
        name: "get_products",
        description: "Mağazadaki tüm ürünleri (ad, kategori, fiyat, stok) listeler.");

    ChatOptions options = new() { Tools = [getProductsTool] };

    // Chat geçmişini in-memory db'den yükle
    var history = await db.ChatMessages
        .Where(m => m.SessionId == sessionId)
        .OrderBy(m => m.CreatedAt)
        .ToListAsync();

    var messages = new List<ChatMessage>();

    // 1) Sistem mesajı: asistanın rolünü tanımlar
    messages.Add(new ChatMessage(ChatRole.System,
        "Sen bir e-ticaret ürün asistanısın. Ürünler hakkındaki sorulara " +
        "get_products tool'undan gelen güncel verilerle Türkçe cevap ver."));

    // 2) Önceki konuşma geçmişini ekle
    foreach (var m in history)
    {
        var role = m.Role == "user" ? ChatRole.User : ChatRole.Assistant;
        messages.Add(new ChatMessage(role, m.Content));
    }

    // 3) Kullanıcının yeni mesajını ekle
    messages.Add(new ChatMessage(ChatRole.User, message));

    ChatResponse response = await chatClient.GetResponseAsync(messages, options);

    // Yeni mesajları geçmişe kaydet
    db.ChatMessages.AddRange(
        new ChatMessageEntity { SessionId = sessionId, Role = "user", Content = message },
        new ChatMessageEntity { SessionId = sessionId, Role = "assistant", Content = response.Text });
    await db.SaveChangesAsync();

    return Results.Ok(new { sessionId, reply = response.Text });
});

// Bir oturumun chat geçmişini görüntüle
app.MapGet("/chat/history", async (string sessionId, AppDbContext db) =>
    await db.ChatMessages
        .Where(m => m.SessionId == sessionId)
        .OrderBy(m => m.CreatedAt)
        .Select(m => new { m.Role, m.Content, m.CreatedAt })
        .ToListAsync());

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();


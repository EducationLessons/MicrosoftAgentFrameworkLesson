using MAF.API.Data;
using MAF.API.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// EF Core InMemory: Product ve ChatMessage verileri burada tutulur.
builder.Services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("AppDb"));

var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
             ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");


//Family Model IDs	Notes
//GPT-4o	gpt-4o, gpt-4o-mini	You already use gpt-4o-mini for your "fast"/"env" keyed clients — good balance of cost/speed.
//    GPT-4.1	gpt-4.1, gpt-4.1 - mini, gpt-4.1 - nano	Larger context window (up to 1M tokens), improved instruction following.
//    GPT-5	gpt-5, gpt-5 - mini, gpt-5 - nano, gpt-5 - chat	Latest generation, if enabled on your account.
//    Reasoning (o-series)	o1, o1-mini, o3, o3-mini, o4-mini	Strong at multi-step reasoning; note limitations below.
//    Legacy	gpt-4-turbo, gpt-4, gpt-3.5 - turbo	Cheaper, older capability.


// UseFunctionInvocation: model, ürün verisine ihtiyaç duyduğunda
// tool fonksiyonunu otomatik olarak çağırır.
builder.Services.AddChatClient(
        new OpenAIClient(apiKey).GetChatClient("gpt-4o").AsIChatClient())
    .UseFunctionInvocation().UseLogging();


// AddKeyedChatClient: aynı uygulamada birden fazla chat client'ı
// anahtar (key) ile kaydedip ihtiyaca göre farklı modeller kullanmayı sağlar.
builder.Services.AddKeyedChatClient(
        "fast",
        new OpenAIClient(apiKey).GetChatClient("gpt-4o-mini").AsIChatClient())
    .UseFunctionInvocation();

builder.Services.AddKeyedChatClient(
        "smart",
        new OpenAIClient(apiKey).GetChatClient("gpt-4o").AsIChatClient())
    .UseFunctionInvocation();

// Ollama: lokalde çalışan modele (örn. llama3.2) API key olmadan bağlanır.
// OllamaApiClient, IChatClient'ı doğrudan implemente eder.
// Önce lokalde `ollama pull llama3.2` ve `ollama serve` çalıştırılmalıdır.
builder.Services.AddKeyedChatClient(
        "ollama",
        new OllamaApiClient(new Uri("http://localhost:11434"), "llama3.2"))
    .UseFunctionInvocation();

// Ortama göre chat client: Development'ta lokal Ollama (ücretsiz, hızlı deneme),
// Production'da OpenAI gpt-4o-mini kullanılır. Endpoint kodu değişmez;
// [FromKeyedServices("env")] ile hangi ortamdaysa o client çözümlenir.
builder.Services.AddKeyedChatClient(
        "env",
        builder.Environment.IsDevelopment()
            ? new OllamaApiClient(new Uri("http://localhost:11434"), "llama3.2")
            : new OpenAIClient(apiKey).GetChatClient("gpt-4o-mini").AsIChatClient())
    .UseFunctionInvocation();

// LLMValidator: LLM tabanlı semantik validasyon (ton, dilbilgisi, uygunluk).
// Endpoint'ler ve detaylar için: Validation/LlmValidationExamples.cs
builder.Services.AddLlmValidationExamples();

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

// Keyed chat client örneği: ?model=fast (gpt-4o-mini) veya ?model=smart (gpt-4o)
// [FromKeyedServices] yerine burada anahtar query string'den geldiği için
// IServiceProvider.GetRequiredKeyedService ile çözümlüyoruz.
app.MapGet("/chat/keyed", async (string message, string? model, IServiceProvider sp) =>
{
    var key = model is "smart" ? "smart" : "fast";
    var chatClient = sp.GetRequiredKeyedService<IChatClient>(key);

    ChatResponse response = await chatClient.GetResponseAsync(message);

    return Results.Ok(new { model = key, reply = response.Text });
});

// Anahtar sabitse [FromKeyedServices] ile doğrudan parametreye enjekte edilebilir.
app.MapGet("/chat/smart", async (string message,
    [FromKeyedServices("smart")] IChatClient chatClient) =>
{
    ChatResponse response = await chatClient.GetResponseAsync(message);
    return Results.Ok(new { model = "smart", reply = response.Text });
});

// Ollama örneği: lokal modelle sohbet (OpenAI'ye istek gitmez, veri dışarı çıkmaz).
app.MapGet("/chat/ollama", async (string message,
    [FromKeyedServices("ollama")] IChatClient chatClient) =>
{
    ChatResponse response = await chatClient.GetResponseAsync(message);
    return Results.Ok(new { model = "ollama/llama3.2", reply = response.Text });
});

// Bir oturumun chat geçmişini görüntüle
app.MapGet("/chat/history", async (string sessionId, AppDbContext db) =>
    await db.ChatMessages
        .Where(m => m.SessionId == sessionId)
        .OrderBy(m => m.CreatedAt)
        .Select(m => new { m.Role, m.Content, m.CreatedAt })
        .ToListAsync());

// LLMValidator örnek endpoint'leri: /validate/tone, /validate/grammar,
// /validate/review, /validate/proposal
app.MapLlmValidationEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();


using Part3.Publish.Api.Shared;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddOpenRouterChatClient();

// Eksik parametre, exception sayfası yerine temiz bir JSON 400 döndürür.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseStatusCodePages();
app.MapDefaultEndpoints();

await app.RunAsync();

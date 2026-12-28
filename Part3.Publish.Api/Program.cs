using Part3.Publish.Api.Shared;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddOpenRouterChatClient();

// A missing parameter returns a clean JSON 400 instead of an exception page.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseStatusCodePages();
app.MapDefaultEndpoints();

await app.RunAsync();

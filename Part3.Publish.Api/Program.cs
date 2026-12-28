using Part3.Publish.Api.Shared;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddOpenRouterChatClient();

var app = builder.Build();
app.MapDefaultEndpoints();

app.Run();

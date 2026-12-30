using Part3.Publish.Api.Lessons.L3_01_ChoosingHosting;
using Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;
using Part3.Publish.Api.Lessons.L3_04_OpenAICompatibleEndpoints;
using Part3.Publish.Api.Shared;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddOpenRouterChatClient();

// Eksik parametre, exception sayfası yerine temiz bir JSON 400 döndürür.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddProblemDetails();

builder.AddLesson302();
builder.AddLesson304();

var app = builder.Build();
app.UseStatusCodePages();
app.MapDefaultEndpoints();

app.MapLesson301();
app.MapLesson302();
app.MapLesson304();

await app.RunAsync();

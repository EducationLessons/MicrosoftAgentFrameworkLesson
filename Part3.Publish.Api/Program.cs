using Part3.Publish.Api.Lessons.L3_01_ChoosingHosting;
using Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;
using Part3.Publish.Api.Lessons.L3_03_BackgroundServices;
using Part3.Publish.Api.Lessons.L3_04_OpenAICompatibleEndpoints;
using Part3.Publish.Api.Lessons.L3_05_PublishingOverA2A;
using Part3.Publish.Api.Lessons.L3_06_AgUiWebClient;
using Part3.Publish.Api.Lessons.L3_07_SignInAndIsolation;
using Part3.Publish.Api.Lessons.L3_08_Observability;
using Part3.Publish.Api.Lessons.L3_09_DurableAgents;
using Part3.Publish.Api.Lessons.L3_10_ContainersWithAspire;
using Part3.Publish.Api.Lessons.L3_11_FoundryHostedAgents;
using Part3.Publish.Api.Lessons.L3_12_ContainerAppsAndKubernetes;
using Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;
using Part3.Publish.Api.Shared;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddOpenRouterChatClient();

// Eksik parametre, exception sayfası yerine temiz bir JSON 400 döndürür.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddProblemDetails();

builder.AddLesson302();
builder.AddLesson303();
builder.AddLesson304();
builder.AddLesson305();
builder.AddLesson306();
builder.AddLesson307();
builder.AddLesson308();
builder.AddLesson309();
builder.AddLesson310();
builder.AddLesson312();

var app = builder.Build();
app.UseStatusCodePages();
app.MapDefaultEndpoints();

app.MapLesson301();
app.MapLesson302();
app.MapLesson303();
app.MapLesson304();
app.MapLesson305();
app.MapLesson306();
app.MapLesson307();
app.MapLesson308();
app.MapLesson309();
app.MapLesson310();
app.MapLesson311();
app.MapLesson312();
app.MapLesson313();

await app.RunAsync();

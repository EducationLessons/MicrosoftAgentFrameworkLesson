using Part1.ExtensionsAI.Api.Lessons.L1_03_DotNetAiStack;
using Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;
using Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;
using Part1.ExtensionsAI.Api.Shared;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddOpenRouterChatClient();

var app = builder.Build();
app.MapDefaultEndpoints();

app.MapLesson103();
app.MapLesson104();
app.MapLesson107();

app.Run();

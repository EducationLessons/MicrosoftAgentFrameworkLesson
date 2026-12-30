using Part2.AgentFramework.Api.Lessons.L2_01_WhatAgentsAre;
using Part2.AgentFramework.Api.Lessons.L2_02_FirstAgent;
using Part2.AgentFramework.Api.Lessons.L2_03_Streaming;
using Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes;
using Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;
using Part2.AgentFramework.Api.Lessons.L2_06_MultiModels;
using Part2.AgentFramework.Api.Lessons.L2_07_DevUI;
using Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;
using Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;
using Part2.AgentFramework.Api.Lessons.L2_10_WebSearchCodeInterpreter;
using Part2.AgentFramework.Api.Lessons.L2_11_HostedMcpTools;
using Part2.AgentFramework.Api.Lessons.L2_12_BuildMcpServer;
using Part2.AgentFramework.Api.Lessons.L2_13_AgentAsTool;
using Part2.AgentFramework.Api.Lessons.L2_14_AgentSkills;
using Part2.AgentFramework.Api.Lessons.L2_15_SkillsFromMcp;
using Part2.AgentFramework.Api.Lessons.L2_16_CodeAct;
using Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState;
using Part2.AgentFramework.Api.Lessons.L2_18_PersistingChatHistory;
using Part2.AgentFramework.Api.Lessons.L2_19_ContextProviders;
using Part2.AgentFramework.Api.Lessons.L2_20_Compaction;
using Part2.AgentFramework.Api.Lessons.L2_21_RagWithAgent;
using Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware;
using Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState;
using Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions;
using Part2.AgentFramework.Api.Shared;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddOpenRouterChatClient();

// Eksik parametre, exception sayfası yerine temiz bir JSON 400 döndürür.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddProblemDetails();

builder.AddLesson207();
builder.AddLesson208();
builder.AddLesson210();
builder.AddLesson211();
builder.AddLesson212();
builder.AddLesson215();
builder.AddLesson216();
builder.AddLesson218();
builder.AddLesson221();
builder.AddLesson222();
builder.AddLesson224();

var app = builder.Build();
app.UseStatusCodePages();
app.UseUtf8ServerSentEvents();
app.MapDefaultEndpoints();

app.MapLesson201();
app.MapLesson202();
app.MapLesson203();
app.MapLesson204();
app.MapLesson205();
app.MapLesson206();
app.MapLesson207();
app.MapLesson208();
app.MapLesson209();
app.MapLesson210();
app.MapLesson211();
app.MapLesson212();
app.MapLesson213();
app.MapLesson214();
app.MapLesson215();
app.MapLesson216();
app.MapLesson217();
app.MapLesson218();
app.MapLesson219();
app.MapLesson220();
app.MapLesson221();
app.MapLesson222();
app.MapLesson223();
app.MapLesson224();

await app.RunAsync();

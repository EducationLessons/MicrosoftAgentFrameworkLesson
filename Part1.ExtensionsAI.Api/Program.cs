using Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs;
using Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature;
using Part1.ExtensionsAI.Api.Lessons.L1_03_DotNetAiStack;
using Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;
using Part1.ExtensionsAI.Api.Lessons.L1_05_StreamingResponses;
using Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;
using Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;
using Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput;
using Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;
using Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;
using Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;
using Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;
using Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;
using Part1.ExtensionsAI.Api.Lessons.L1_14_CachingResponses;
using Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;
using Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;
using Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;
using Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentExtraction;
using Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;
using Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;
using Part1.ExtensionsAI.Api.Lessons.L1_22_EvaluatingResponses;
using Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;
using Part1.ExtensionsAI.Api.Shared;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddOpenRouterChatClient();
builder.AddOpenRouterEmbeddingGenerator();

// A missing parameter returns a clean JSON 400 instead of an exception page.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddProblemDetails();

builder.AddLesson104();
builder.AddLesson106();
builder.AddLesson110();
builder.AddLesson111();
builder.AddLesson112();
builder.AddLesson113();
builder.AddLesson114();
builder.AddLesson115();
builder.AddLesson116();
builder.AddLesson117();
builder.AddLesson119();
builder.AddLesson120();
builder.AddLesson121();
builder.AddLesson122();
builder.AddLesson123();

var app = builder.Build();
app.UseStatusCodePages();
app.MapDefaultEndpoints();

app.MapLesson101();
app.MapLesson102();
app.MapLesson103();
app.MapLesson104();
app.MapLesson105();
app.MapLesson106();
app.MapLesson107();
app.MapLesson108();
app.MapLesson109();
app.MapLesson110();
app.MapLesson111();
app.MapLesson112();
app.MapLesson113();
app.MapLesson114();
app.MapLesson115();
app.MapLesson116();
app.MapLesson117();
app.MapLesson119();
app.MapLesson120();
app.MapLesson121();
app.MapLesson122();
app.MapLesson123();

app.Run();

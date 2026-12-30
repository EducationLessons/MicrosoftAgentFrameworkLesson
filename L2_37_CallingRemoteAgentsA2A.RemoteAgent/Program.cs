// Ders 2.37: hukuk ekibinin agent'ını A2A ile diğer uygulamalara sunan uzak uygulama.

// Hosting paketleri önizleme sürümündedir. Bu satır olmadan derleme MAAI001 hatasıyla durur.
#pragma warning disable MAAI001

using System.ClientModel;
using A2A.AspNetCore;
using L2_37_CallingRemoteAgentsA2A.RemoteAgent;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using OpenAI;
using ServiceDefaults;

const string agentName = "contract-review";
const string agentPath = "/a2a/contract-review";

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

string apiKey = builder.Configuration["OpenRouter:ApiKey"]
    ?? throw new InvalidOperationException("OpenRouter:ApiKey eksik. Uygulamayı AppHost üzerinden başlatın.");
string model = builder.Configuration["OpenRouter:Model"]
    ?? throw new InvalidOperationException("OpenRouter:Model eksik.");
string endpoint = builder.Configuration["OpenRouter:Endpoint"]
    ?? throw new InvalidOperationException("OpenRouter:Endpoint eksik.");
string publicUrl = builder.Configuration["PublicUrl"]
    ?? throw new InvalidOperationException("PublicUrl eksik. Uygulamayı AppHost üzerinden başlatın.");

IChatClient openRouterClient = new OpenAIClient(
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
    .GetChatClient(model)
    .AsIChatClient();

builder.Services.AddChatClient(openRouterClient)
    .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);

// Normal bir agent. Hukuk ekibinin kurallarını yalnızca bu uygulama bilir.
builder.AddAIAgent(agentName, (services, name) => services.GetRequiredService<IChatClient>().AsAIAgent(
        name: name,
        instructions: """
            Hukuk ekibi adına sözleşme şartlarını incele. Bir ya da iki kısa cümleyle cevap ver.
            Yalnızca şu kuralları kullan:
            - Otomatik yenileme: en fazla 12 ay. Daha uzunu için hukuk direktörünün onayı gerekir.
            - Sorumluluk üst sınırı: en az 1 milyon euro. Sınırsız sorumluluk hiçbir zaman kabul edilmez.
            - Ödeme vadesi: en fazla 60 gün.
            Hiçbir kural uymuyorsa, hukuk ekibinin incelemesi gerektiğini söyle.
            """))
    // Konuşmaları bellekte tutar. Örnekte giriş yoktur, bu yüzden isolation key'i olmayan çağıranlar da kabul edilir.
    .WithInMemorySessionStore(options => options.AllowMissingIsolationKey = true)
    .AddA2AServer();

var app = builder.Build();
app.MapDefaultEndpoints();

// Soruları alan adres.
app.MapA2AHttpJson(agentName, agentPath);

// /.well-known/agent-card.json adresindeki agent card. Diğer uygulamalar önce bunu okur.
app.MapWellKnownAgentCard(ContractReviewCard.Create(publicUrl + agentPath));

await app.RunAsync();

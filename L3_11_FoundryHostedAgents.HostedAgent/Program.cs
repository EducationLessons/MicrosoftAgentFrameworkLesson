// Ders 3.11: normal bir agent'ı Foundry Hosted Agent'a dönüştüren birkaç satır.

using L3_11_FoundryHostedAgents.HostedAgent;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Foundry.Hosting;

// Foundry'nin beklediği sunucu: 8088 portu (ya da PORT değişkeni), /readiness ve OpenTelemetry hazır gelir.
AgentHostBuilder builder = AgentHost.CreateBuilder(args);

AIAgent agent = RunningCoach.Create(builder.Configuration);

// Bir container yalnızca bir agent sunar. İkinci bir AddFoundryResponses çağrısı hata verir.
builder.WebApplicationBuilder.AddFoundryResponses(agent);
builder.RegisterProtocol("responses", endpoints => endpoints.MapFoundryResponses());

await builder.Build().RunAsync();

// Bir agent'ı AG-UI ile açar. Akan event'leri olduğu gibi görmek için, sayfa olmadan.

using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_06_AgUiWebClient;

public static class RawEvents
{
    private const string AgentName = "SeatFinder";

    public static void Register(WebApplicationBuilder builder)
    {
        // Yalnızca AG-UI event'lerinin JSON ayarını yapar. Endpoint ya da giriş kontrolü eklemez.
        builder.Services.AddAGUIServer();

        builder.AddAIAgent(AgentName, (services, name) => services
            .GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: name,
                instructions: "Bir sinemada çalışıyorsun. Boş koltukları yalnızca tool'dan öğren. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(Hall.GetFreeSeats)])
            .WithTelemetry());
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        // Tek bir POST endpoint'i: AG-UI JSON'u girer, event akışı çıkar.
        lesson.MapAGUIServer(AgentName, "/raw-events");
    }
}

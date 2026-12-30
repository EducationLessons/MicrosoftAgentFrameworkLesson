// Bir agent'ı A2A adresinde yayınlar. Artık başka uygulamalar ona mesaj gönderebilir.

// Hosting paketi önizleme sürümündedir. Bu satır olmadan derleme MAAI001 hatasıyla durur.
#pragma warning disable MAAI001

using A2A;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_05_PublishingOverA2A;

public static class PublishAgent
{
    public const string AgentName = "delivery-help";
    public const string Path = "/3-05/delivery-help";

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(
                    name: name,
                    instructions: """
                        Diğer ekiplerin teslimat sorularını cevapla. Bir ya da iki kısa cümleyle cevap ver.
                        Yalnızca şu kuralları kullan:
                        - Standart teslimat 3 iş günü sürer ve 5 euro tutar. 50 eurodan itibaren ücretsizdir.
                        - Hızlı teslimat 1 iş günü sürer ve 12 euro tutar. 14:00'ten sonraki siparişler ertesi iş günü yola çıkar.
                        - Almanya, Avusturya ve Hollanda'ya teslimat yapılır.
                        Hiçbir kural uymuyorsa, kargo ekibinin bakması gerektiğini söyle.
                        """)
                .WithTelemetry())
            .AddA2AServer(options => options.ServerOptions = new A2AServerOptions { SupportedInputModes = ["text/plain"] });
    }

    public static void Map(WebApplication app)
    {
        // Bu yolun altına /message:send ve /message:stream adreslerini ekler.
        app.MapA2AHttpJson(AgentName, Path);
    }
}

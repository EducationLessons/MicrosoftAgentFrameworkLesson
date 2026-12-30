// Aynı uygulamada ikinci bir agent. Session store'u olduğu için konuşmayı hatırlar.

#pragma warning disable MAAI001

using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_05_PublishingOverA2A;

public static class KeepConversation
{
    private const string AgentName = "return-help";
    public const string Path = "/3-05/return-help";

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(
                    name: name,
                    instructions: """
                        Diğer ekiplere bir müşterinin ürünü iade edip edemeyeceğini söyle. Bir ya da iki kısa cümleyle cevap ver.
                        Yalnızca şu kuralları kullan:
                        - İade, teslimattan sonraki 30 gün içinde mümkündür.
                        - Açılmış yazılım ve açılmış kulaklık iade edilemez.
                        Ürünü, teslimattan bu yana geçen günü ya da açılıp açılmadığını bilmiyorsan tek bir kısa soru sor.
                        """)
                .WithTelemetry())
            // Konuşma, context ID ile bulunur. Örnekte giriş yoktur, bu yüzden isolation key'i olmayan çağıranlar da kabul edilir.
            .WithInMemorySessionStore(options => options.AllowMissingIsolationKey = true)
            .AddA2AServer();
    }

    public static void Map(WebApplication app)
    {
        app.MapA2AHttpJson(AgentName, Path);
    }
}

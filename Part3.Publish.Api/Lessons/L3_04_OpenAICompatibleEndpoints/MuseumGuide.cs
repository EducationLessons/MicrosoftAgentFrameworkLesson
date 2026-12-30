// 01, 02 ve 03 numaralı dosyaların ortak agent'ı. Tur saatlerini yalnızca tool'dan öğrenebilir.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir.
#pragma warning disable MAAI001

using System.ComponentModel;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_04_OpenAICompatibleEndpoints;

public static class MuseumGuide
{
    public const string AgentName = "MuseumGuide";

    // OpenAI istemcisine verilecek adres. İstemci, sonuna /chat/completions ya da /responses ekler.
    public const string BasePath = "/3-04/museum-guide/v1";

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(
                    name: name,
                    instructions: "Bir müzenin ziyaretçi rehberisin. Tur saatlerini yalnızca tool'dan öğren. En fazla iki kısa cümleyle cevap ver.",
                    tools: [AIFunctionFactory.Create(GetTourTimes)])
                .WithTelemetry())
            // Bu derste oturum açma yok, bu yüzden bütün çağıranlar aynı store'u paylaşır. Gerçek bir uygulamada bunu yapmayın.
            .WithInMemorySessionStore(isolation => isolation.AllowMissingIsolationKey = true);
    }

    [Description("Bugünkü rehberli turların saatlerini ve buluşma yerini döndürür.")]
    private static string GetTourTimes()
    {
        return "Turlar 11:20 ve 15:40'ta başlar. Buluşma yeri: mavi merdiven.";
    }
}

// Bu dersin modellerini tutar ve her model için ayrı bir IChatClient kaydeder.

using Microsoft.Extensions.AI;
using OpenAI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover;

public static class ModelClients
{
    // Ucuz ve hızlı model: basit sorular için.
    public const string Small = "mistralai/mistral-5-flash";

    // Güçlü ama pahalı model: zor sorular için.
    public const string Large = "openai/gpt-6-sol";

    // Böyle bir model yoktur, bu yüzden çağrısı hep başarısız olur. Failover'ı her çalıştırmada görmek içindir.
    public const string Missing = "openai/this-model-does-not-exist";

    public static void AddClients(WebApplicationBuilder builder)
    {
        foreach (string model in (string[])[Small, Large, Missing])
        {
            // Key, modelin adıdır. Router'lar bir istemciyi bu adla ister ve hep aynı nesneyi alır.
            builder.Services.AddKeyedChatClient(model, provider => provider.GetRequiredService<OpenAIClient>().GetChatClient(model).AsIChatClient())
                .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
        }
    }
}

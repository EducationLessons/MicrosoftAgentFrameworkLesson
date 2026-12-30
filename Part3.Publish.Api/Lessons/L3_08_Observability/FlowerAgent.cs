// Dersin agent'ı. Telemetriyi iki yerde açar: model çağrıları için ve agent için.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace Part3.Publish.Api.Lessons.L3_08_Observability;

public static class FlowerAgent
{
    // İki ayrı ad: böylece yalnızca model çağrılarının metriklerini dışa aktarabiliriz, agent çalıştırmalarınınkini değil.
    private const string AgentSource = "FlowerShop.Agent";
    public const string ModelSource = "FlowerShop.Model";

    public const string Name = "FlowerHelper";

    public static void Register(WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<FlowerOrders>();
        builder.Services.AddKeyedSingleton<AIAgent>(Name, (services, _) => Create(services, Name));

        // Bu satır olmazsa span'ler hiç oluşmaz.
        builder.Services.AddOpenTelemetry().WithTracing(tracing => tracing.AddSource(AgentSource, ModelSource));
    }

    public static AIAgent Create(IServiceProvider services, string name, bool hideContent = false)
    {
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();
        string model = services.GetRequiredService<IConfiguration>()["OpenRouter:Model"]
            ?? throw new InvalidOperationException("OpenRouter:Model eksik.");

        // Her model çağrısını bir "chat" span'i olarak kaydeder.
        IChatClient chatClient = services.GetRequiredService<OpenAIClient>().GetChatClient(model).AsIChatClient()
            .AsBuilder()
            .UseOpenTelemetry(loggerFactory, ModelSource, telemetry => telemetry.EnableSensitiveData &= !hideContent)
            .Build();

        // Her çalıştırmayı bir "invoke_agent", her tool çağrısını bir "execute_tool" span'i olarak kaydeder.
        return chatClient
            .AsAIAgent(
                name: name,
                instructions: "Bir çiçekçinin müşterilerine yardım et. Teslimat durumunu yalnızca tool'dan al. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(services.GetRequiredService<FlowerOrders>().GetDelivery)],
                loggerFactory: loggerFactory)
            .AsBuilder()
            .UseOpenTelemetry(AgentSource, telemetry => telemetry.EnableSensitiveData &= !hideContent)
            .Build();
    }
}

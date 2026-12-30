// Aynı API'ye ikinci bir agent ekler. Bu agent, istemcinin gönderdiği bir ayarı kabul eder: temperature.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.OpenAI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_04_OpenAICompatibleEndpoints;

public static class SecondAgent
{
    private const string AgentName = "LabelWriter";

    public static void Register(WebApplicationBuilder builder)
    {
        builder.AddAIAgent(AgentName, (services, name) => services
            .GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: name,
                instructions: "Verilen eser için müze etiketi yaz. Tek bir kısa cümle yaz.")
            .WithTelemetry());
    }

    public static void Map(WebApplication app)
    {
        app.MapOpenAIChatCompletions(
            app.Services.GetRequiredKeyedService<AIAgent>(AgentName),
            "/3-04/label-writer/v1/chat/completions",
            new OpenAIChatCompletionsMapOptions { RunOptionsFactory = AcceptTemperature });
    }

    private static ChatClientAgentRunOptions AcceptTemperature(OpenAIChatCompletionRequestInfo request)
    {
        // Sınırı yine sunucu koyar: 1'den büyük değerler 1 olur.
        float? temperature = request.Temperature is { } value ? Math.Clamp(value, 0f, 1f) : null;

        // Geri kalan ayarları varsayılan kural reddeder.
        request.Temperature = null;
        OpenAIChatCompletionsMapOptions.RejectRequestSettings(request);

        return new ChatClientAgentRunOptions(new ChatOptions { Temperature = temperature });
    }
}

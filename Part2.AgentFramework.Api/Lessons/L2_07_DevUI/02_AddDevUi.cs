// Agent'ları tarayıcıda denemeye yarayan DevUI'ı yalnızca Development ortamında ekler.

using Microsoft.Agents.AI.DevUI;

namespace Part2.AgentFramework.Api.Lessons.L2_07_DevUI;

public static class AddDevUi
{
    public static void AddServices(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment())
        {
            return;
        }

        // DevUI, agent'larla OpenAI uyumlu bu iki API üzerinden konuşur.
        builder.Services.AddOpenAIResponses();
        builder.Services.AddOpenAIConversations();
        builder.Services.AddDevUI();
    }

    public static void Map(WebApplication app)
    {
        // Development ortamı dışında bu adreslerin hiçbiri yoktur.
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        app.MapOpenAIResponses();
        app.MapOpenAIConversations();
        app.MapDevUI();
    }
}

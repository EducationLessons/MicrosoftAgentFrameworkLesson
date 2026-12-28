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

        // DevUI talks to the agents through these two OpenAI-compatible APIs.
        builder.Services.AddOpenAIResponses();
        builder.Services.AddOpenAIConversations();
        builder.Services.AddDevUI();
    }

    public static void Map(WebApplication app)
    {
        // Outside development none of these addresses exist.
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        app.MapOpenAIResponses();
        app.MapOpenAIConversations();
        app.MapDevUI();
    }
}

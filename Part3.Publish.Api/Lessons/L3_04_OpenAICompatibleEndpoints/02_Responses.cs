// Aynı agent'ı Responses ve Conversations protokolleriyle açar. Konuşmayı sunucu saklar.

using Microsoft.Agents.AI;

namespace Part3.Publish.Api.Lessons.L3_04_OpenAICompatibleEndpoints;

public static class Responses
{
    public static void Register(WebApplicationBuilder builder)
    {
        builder.AddOpenAIResponses();
        builder.AddOpenAIConversations();
    }

    public static void Map(WebApplication app)
    {
        var agent = app.Services.GetRequiredKeyedService<AIAgent>(MuseumGuide.AgentName);

        // "previous_response_id", agent'ın session store'u ile çalışır. Store yoksa hata vermeden yok sayılır.
        app.MapOpenAIResponses(agent, $"{MuseumGuide.BasePath}/responses");

        // Yol her zaman /v1/conversations'dır, bu yüzden öndeki kısım bir grupla verilir.
        // Uygulama başına yalnızca bir kez çağırın: ikinci çağrı bütün route'ları bozar.
        app.MapGroup("/3-04/museum-guide").MapOpenAIConversations();
    }
}

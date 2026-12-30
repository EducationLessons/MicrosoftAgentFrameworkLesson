// Ders 2.37 (Uzak agent'ları A2A ile çağırma): agent card'ı okuyan HttpClient'ı kaydeder ve endpoint'leri /2-37 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_37_CallingRemoteAgentsA2A;

public static class Lesson
{
    public static void AddLesson237(this WebApplicationBuilder builder)
    {
        // Bu client yalnızca agent card'ı okur. Küçük bir dosyadır, bu yüzden beş saniye yeter.
        builder.Services.AddHttpClient<ContractReviewAgent>(client => client.Timeout = TimeSpan.FromSeconds(5));
    }

    public static void MapLesson237(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-37");

        ReadAgentCard.Map(lesson);
        AskRemoteAgent.Map(lesson);
        ContinueConversation.Map(lesson);
        StreamAnswer.Map(lesson);
        RemoteAgentAsTool.Map(lesson);
        RemoteAgentNotReachable.Map(lesson);
    }
}

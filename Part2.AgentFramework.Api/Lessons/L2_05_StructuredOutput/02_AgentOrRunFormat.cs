// Cevap formatını agent için kalıcı ya da tek bir çalıştırma için geçici olarak ayarlar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;

public static class AgentOrRunFormat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/agent-or-run-format", RunBothAsync);
    }

    private async static Task<AgentOrRunFormatResponse> RunBothAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Format bu agent'ın bir parçasıdır, bu yüzden her çalıştırma JSON olarak bir plan döndürür.
        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "TaskOrganizer",
                ChatOptions = new ChatOptions
                {
                    Instructions = "Kullanıcının görevini en fazla üç kısa adıma böl.",
                    ResponseFormat = ChatResponseFormat.ForJsonSchema<TaskPlan>()
                }
            })
            .WithTelemetry();

        // Burada tür yok: cevap normal bir AgentResponse'tur ve Text'i JSON'dur.
        AgentResponse json = await agent.RunAsync(task, cancellationToken: cancellationToken);

        // Tek bir çalıştırmanın formatı, agent'ın formatının yerine geçer.
        var options = new AgentRunOptions { ResponseFormat = ChatResponseFormat.Text };
        AgentResponse text = await agent.RunAsync(task, options: options, cancellationToken: cancellationToken);

        return new AgentOrRunFormatResponse(json.Text, text.Text);
    }
}

public record AgentOrRunFormatResponse(string WithAgentFormat, string WithRunFormat);

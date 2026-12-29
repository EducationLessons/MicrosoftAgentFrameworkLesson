// Agent'ın cevabı beklenen türe çevrilemediğinde hatayı yakalar.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;

public static class UnreadableAnswer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/unreadable-answer", RunAsync);
    }

    private async static Task<IResult> RunAsync(
        string task, int? maxOutputTokens, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "Kullanıcının görevini en fazla beş kısa adıma böl.")
            .WithTelemetry();

        // Küçük bir sınır cevabı keser, böylece hatayı görebiliriz.
        var options = new ChatClientAgentRunOptions(new ChatOptions { MaxOutputTokens = maxOutputTokens });

        // Cevap bir TaskPlan olmasa bile bu satır hata vermez.
        AgentResponse<TaskPlan> response = await agent.RunAsync<TaskPlan>(task, options: options, cancellationToken: cancellationToken);

        try
        {
            // Result JSON'u okur, bu yüzden hata burada ortaya çıkar.
            return Results.Ok(response.Result);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            // JsonException: metin bir TaskPlan değil. InvalidOperationException: metin yok.
            return Results.Problem(
                $"Agent eksiksiz bir plan döndürmedi. Bitiş nedeni: {response.FinishReason}. Metin: '{response.Text}'",
                statusCode: StatusCodes.Status502BadGateway);
        }
    }
}

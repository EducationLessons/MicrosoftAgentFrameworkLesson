// Tool, kullanıcıyı nereden öğrenir? Yanlış yol modelden, doğru yol token'dan alır.

using System.Security.Claims;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_07_SignInAndIsolation;

public static class UserFromToken
{
    public static void Map(RouteGroupBuilder lesson)
    {
        // Yanlış: çalışanın adını model doldurur ve bu adı mesajdan alır.
        lesson.MapGet("/user-from-model", (string question, IChatClient chatClient, CancellationToken cancellationToken) =>
            AskAsync(question, AIFunctionFactory.Create(VacationTools.GetVacationDays), chatClient, cancellationToken));

        // Doğru: tool'un çalışan için parametresi yoktur. Kullanıcıyı token'dan zaten bilir.
        lesson.MapGet("/user-from-token", (string question, ClaimsPrincipal user, IChatClient chatClient, CancellationToken cancellationToken) =>
        {
            var vacation = new VacationTools(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return AskAsync(question, AIFunctionFactory.Create(vacation.GetMyVacationDays), chatClient, cancellationToken);
        });
    }

    private async static Task<VacationReply> AskAsync(
        string question, AITool tool, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Her istek için yeni bir agent, çünkü tool tek bir kullanıcıya aittir.
        AIAgent agent = chatClient.AsAIAgent(
                name: "VacationDays",
                instructions: "İzin günleriyle ilgili soruları cevapla. Sayıları yalnızca tool'dan öğren. Tek bir kısa cümleyle cevap ver.",
                tools: [tool])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new VacationReply(response.Text);
    }
}

public record VacationReply(string Answer);

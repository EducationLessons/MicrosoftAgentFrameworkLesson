// Ana agent'ın, soruya göre iki uzmandan birini, ikisini ya da hiçbirini seçtiğini gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_13_AgentAsTool;

public static class ChooseSpecialist
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/choose-specialist", AskAsync);
    }

    private async static Task<RunResult> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Seçimi model yapar. Burada if yoktur; model uzmanların adlarını ve açıklamalarını okur.
        AIAgent officeAssistant = chatClient
            .AsAIAgent(
                name: "OfficeAssistant",
                instructions: "Toplantı planlamaya yardım et. Yalnızca tool'ların döndürdüğü bilgileri kullan. Kısa cevap ver.",
                tools:
                [
                    Specialists.CreateRoomAgent(chatClient).AsAIFunction(),
                    Specialists.CreateCateringAgent(chatClient).AsAIFunction()
                ])
            .WithTelemetry();

        AgentResponse response = await officeAssistant.RunAsync(question, cancellationToken: cancellationToken);

        return RunResult.From(response);
    }
}

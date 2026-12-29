// Aynı modeli kullanan iki agent'ın, farklı talimatlarla farklı işler yaptığını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_02_FirstAgent;

public static class InstructionsAndName
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/instructions-and-name", RunBothAsync);
    }

    private async static Task<AgentAnswer[]> RunBothAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Aynı model, iki agent. Talimatlar model için, ad sizin içindir.
        AIAgent organizer = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "Kullanıcının görevini en fazla beş kısa, numaralı adıma böl. Yalnızca adımları döndür.")
            .WithTelemetry();

        AIAgent shopper = chatClient
            .AsAIAgent(
                name: "ShoppingHelper",
                instructions: "Kullanıcının görevi için satın alınacak en fazla beş şeyi virgülle ayırarak listele. Yalnızca listeyi döndür.")
            .WithTelemetry();

        AgentResponse steps = await organizer.RunAsync(task, cancellationToken: cancellationToken);
        AgentResponse shoppingList = await shopper.RunAsync(task, cancellationToken: cancellationToken);

        return
        [
            new AgentAnswer(organizer.Name, steps.Text),
            new AgentAnswer(shopper.Name, shoppingList.Text)
        ];
    }
}

public record AgentAnswer(string? AgentName, string Answer);

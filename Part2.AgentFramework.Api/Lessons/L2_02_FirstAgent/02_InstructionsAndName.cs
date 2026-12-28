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

    private static async Task<AgentAnswer[]> RunBothAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Same model, two agents. The instructions are for the model, the name is for you.
        AIAgent organizer = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "Break the user's task into at most five short, numbered steps. Return only the steps.")
            .WithTelemetry();

        AIAgent shopper = chatClient
            .AsAIAgent(
                name: "ShoppingHelper",
                instructions: "List at most five things to buy for the user's task, separated by commas. Return only the list.")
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

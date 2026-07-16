using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using MicrosoftAgentFrameworkLesson.ConsoleApp.Models;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4;

/// <summary>
/// DEMO 2 — Event Planning with Structured Output
///
/// This demo shows how to generate structured event plans from
/// natural language descriptions.
/// </summary>
public static class Demo2_EventPlanning
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 2 — Event Planning with Structure       ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var agent = StructuredOutputSetup.CreateStructuredAgent<EventPlan>(
            chatClient,
            agentName: "EventPlanner",
            instructions: "You are an event planning assistant. Based on user input, " +
                         "create a structured event plan with title, date, location, " +
                         "expected attendees, budget, and activity list.",
            schemaDescription: "Event plan with title, date, location, attendees, budget, and activities"
        );

        // Example 1: Corporate team building
        Console.WriteLine("── Example 1: Plan a team building event ──\n");
        const string request1 = """
            I need to organize a team building event for our engineering department
            next month. We have about 50 people, and I'm thinking of a budget around
            $5,000. The event should be somewhere outdoors in Seattle, maybe a park
            or recreation area. Include activities like team games, BBQ lunch, and
            trust-building exercises.
            """;

        Console.WriteLine("Request:");
        Console.WriteLine(request1);
        Console.WriteLine("\nGenerating event plan...\n");

        var response1 = await agent.RunAsync<EventPlan>(request1, serializerOptions: JsonSerializerOptions.Web);
        var plan1 = response1.Result;

        Console.WriteLine("Generated Event Plan:");
        StructuredOutputSetup.PrintJson(plan1);

        // Example 2: Birthday party
        Console.WriteLine("\n\n── Example 2: Plan a birthday celebration ──\n");
        const string request2 = """
            Help me plan a surprise birthday party for my friend turning 30.
            I want to do it on March 15th at a nice restaurant downtown.
            Expecting around 20-25 guests. Budget is flexible, maybe $2,000-3,000.
            Activities should include dinner, cake cutting, games, and karaoke.
            """;

        Console.WriteLine("Request:");
        Console.WriteLine(request2);
        Console.WriteLine("\nGenerating event plan...\n");

        var response2 = await agent.RunAsync<EventPlan>(request2, serializerOptions: JsonSerializerOptions.Web);
        var plan2 = response2.Result;

        Console.WriteLine("Generated Event Plan:");
        StructuredOutputSetup.PrintJson(plan2);

        Console.WriteLine("\n✓ Demo 2 completed successfully!");
    }
}

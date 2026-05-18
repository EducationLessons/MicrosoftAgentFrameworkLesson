using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

internal sealed class CarRentalAvailabilitySkill : AgentClassSkill<CarRentalAvailabilitySkill>
{
    public override AgentSkillFrontmatter Frontmatter { get; } = new(
        "car-availability",
        "Checks availability of specific cars in the rental lot. Use when users ask if a particular model is available.");

    protected override string Instructions => """
        Use this skill to check if a specific car or category is available.
        1. Read the inventory-status resource to see what cars are ready.
        """;

    [AgentSkillResource("inventory-status")]
    [Description("Current list of available cars to rent.")]
    public string InventoryStatus => """
        # Current Available Inventory
        - 2x Toyota Corolla (Sedan)
        - 1x Honda CR-V (SUV)
        - 0x Ford Mustang (Compact) - OUT OF STOCK
        """;
}

public class CarRentalClassSkillDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("--- Car Rental Class-based Skill Demo ---");

        var skill = new CarRentalAvailabilitySkill();
        var skillsProvider = new AgentSkillsProvider(skill);

        var openAiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY") ?? throw new InvalidOperationException("OPEN_AI_KEY is missing");
        
        var agent = new OpenAIClient(openAiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "CarRentalAgent",
                ChatOptions = new() { Instructions = "You are a car availability specialist." },
                AIContextProviders = [skillsProvider]
            });

        Console.WriteLine("Agent configured with class-based skill successfully.");
        
        string question = "Do you have any Ford Mustangs available right now?";
        Console.WriteLine($"\nUser: {question}");
        var response = await agent.RunAsync(question);
        Console.WriteLine($"Agent: {response.Text}");
    }
}

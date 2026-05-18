using System;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

public class CarRentalInlineSkillDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("--- Car Rental Inline Skill Demo ---");

        // Define a code-based skill inline
        var pricingSkill = new AgentInlineSkill(
            name: "car-pricing-skill",
            description: "Calculates total cost for car rentals",
            instructions: """
                Use this skill to determine pricing for a requested car category.
                1. Check the pricing-table resource for the daily rate.
                2. Multiply the rate by the numbers of days requested.
                """)
            .AddResource(
                "pricing-table",
                """
                | Category | Daily Rate |
                |----------|------------|
                | Compact  | $30        |
                | Sedan    | $45        |
                | SUV      | $65        |
                """);

        var skillsProvider = new AgentSkillsProvider(pricingSkill);

        var openAiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY") ?? throw new InvalidOperationException("OPEN_AI_KEY is missing");
        
        var agent = new OpenAIClient(openAiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "CarRentalAgent",
                ChatOptions = new() { Instructions = "You are a helpful car rental computing assistant." },
                AIContextProviders = [skillsProvider]
            });

        Console.WriteLine("Agent configured with inline skill successfully.");
        
        string question = "I want to rent a Sedan for 3 days. What is the total cost?";
        Console.WriteLine($"\nUser: {question}");
        var response = await agent.RunAsync(question);
        Console.WriteLine($"Agent: {response.Text}");
    }
}

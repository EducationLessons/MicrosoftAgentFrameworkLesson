using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

public class CarRentalFileSkillDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("--- Car Rental File-Based Skill Demo ---");

        // The path to the parent directory containing skill folders
        string skillPath = Path.Combine(AppContext.BaseDirectory, "Agents", "Skills");

        // Provide the file-based skills
        var skillsProvider = new AgentSkillsProvider(skillPath);

        // Assume standard endpoint/credentials setup (skipped for brevity, but needed for completeness)
        var openAiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY") ?? throw new InvalidOperationException("OPEN_AI_KEY is missing");
        
        var agent = new OpenAIClient(openAiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "CarRentalAgent",
                ChatOptions = new()
                {
                    Instructions = "You are a helpful car rental assistant.",
                },
                AIContextProviders = [skillsProvider] // Inject the skill!
            });

        Console.WriteLine("Agent configured with file-based skill successfully.");
        
        string question = "What car rental services or rules do you have?";
        Console.WriteLine($"\nUser: {question}");
        var response = await agent.RunAsync(question);
        Console.WriteLine($"Agent: {response.Text}");
    }
}

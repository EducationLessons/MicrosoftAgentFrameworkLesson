using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

public static class TemperatureDemo
{
    // Pet adoption profiles — a fresh domain unrelated to official docs examples
    private static readonly string[] PetProfiles =
    [
        "Luna is a 3-year-old tabby cat who loves sunny windowsills and gentle chin scratches.",
        "Baxter is a 5-year-old golden retriever who knows 12 tricks and adores swimming.",
        "Pepper is a 2-year-old rabbit who enjoys exploring cardboard tunnels and munching kale."
    ];

    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Please set the OPEN_AI_KEY environment variable.");
            return;
        }

        var openAiClient = new OpenAIClient(apiKey);
        IChatClient chatClient = openAiClient
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        // ══════════════════════════════════════════════════════
        // PART 1 — Same Prompt, Different Temperatures
        // ══════════════════════════════════════════════════════
        Console.WriteLine("═══ Part 1: Same Prompt, Different Temperatures ═══\n");

        string adoptionPrompt =
            "Write a one-sentence catchy adoption slogan for this pet:\n" +
            PetProfiles[0]; // Luna the tabby cat

        float[] temperatures = [0.0f, 0.3f, 0.7f, 1.0f];

        foreach (float temp in temperatures)
        {
            Console.WriteLine($"── Temperature: {temp:F1} ──");

            var options = new ChatOptions { Temperature = temp };

            // Generate two responses at the same temperature to show consistency vs. variation
            for (int attempt = 1; attempt <= 2; attempt++)
            {
                var response = await chatClient.GetResponseAsync(adoptionPrompt, options);
                Console.WriteLine($"  Attempt {attempt}: {response.Text}");
            }

            Console.WriteLine();
        }

        // ══════════════════════════════════════════════════════
        // PART 2 — Low Temperature for Factual Tasks
        // ══════════════════════════════════════════════════════
        Console.WriteLine("═══ Part 2: Low Temperature for Factual Tasks ═══\n");

        string factualPrompt =
            "Extract the following fields from this pet profile and return them as a " +
            "comma-separated list: Name, Species, Age, Favorite Activity.\n\n" +
            PetProfiles[1]; // Baxter the golden retriever

        Console.WriteLine($"Prompt: {factualPrompt}\n");

        var lowTempOptions = new ChatOptions { Temperature = 0.0f };

        for (int i = 1; i <= 3; i++)
        {
            var response = await chatClient.GetResponseAsync(factualPrompt, lowTempOptions);
            Console.WriteLine($"  Run {i}: {response.Text}");
        }

        Console.WriteLine("\n→ Low temperature produces consistent, predictable output for data extraction.\n");

        // ══════════════════════════════════════════════════════
        // PART 3 — High Temperature for Creative Tasks
        // ══════════════════════════════════════════════════════
        Console.WriteLine("═══ Part 3: High Temperature for Creative Tasks ═══\n");

        string creativePrompt =
            "Write a short, playful 2-sentence story about this pet finding a forever home:\n\n" +
            PetProfiles[2]; // Pepper the rabbit

        Console.WriteLine($"Prompt: {creativePrompt}\n");

        var highTempOptions = new ChatOptions { Temperature = 1.0f };

        for (int i = 1; i <= 3; i++)
        {
            var response = await chatClient.GetResponseAsync(creativePrompt, highTempOptions);
            Console.WriteLine($"  Story {i}: {response.Text}");
            Console.WriteLine();
        }

        Console.WriteLine("→ High temperature produces diverse, creative variations each time.\n");

        // ══════════════════════════════════════════════════════
        // PART 4 — Temperature Comparison Table
        // ══════════════════════════════════════════════════════
        Console.WriteLine("═══ Part 4: Temperature Comparison Table ═══\n");

        Console.WriteLine($"{"Temperature",-13} {"Best For",-30} {"Trait"}");
        Console.WriteLine(new string('─', 70));
        Console.WriteLine($"{"0.0",-13} {"Data extraction, classification",-30} {"Deterministic, consistent"}");
        Console.WriteLine($"{"0.1 – 0.3",-13} {"Summaries, Q&A, code generation",-30} {"Focused, reliable"}");
        Console.WriteLine($"{"0.4 – 0.6",-13} {"Balanced tasks, drafting",-30} {"Moderate variety"}");
        Console.WriteLine($"{"0.7 – 1.0",-13} {"Creative writing, brainstorming",-30} {"Diverse, imaginative"}");
    }
}

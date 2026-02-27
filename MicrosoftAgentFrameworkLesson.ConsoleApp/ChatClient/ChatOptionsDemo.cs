using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.ChatClient;

/// <summary>
/// Demonstrates ChatOptions: Temperature, MaxOutputTokens, and ConfigureOptions.
/// Scenario: Marketing slogan generator showing how options affect output.
/// </summary>
public static class ChatOptionsDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("Set OPEN_AI_KEY environment variable.");

        IChatClient client = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        Console.WriteLine("====== IChatClient — ChatOptions ======\n");

        const string prompt = "Write a one-sentence slogan for a fitness app.";

        // Demo 1: Low temperature — focused, predictable output
        Console.WriteLine("--- Demo 1: Temperature 0.1 (predictable) ---");
        var r1 = await client.GetResponseAsync(prompt, new ChatOptions { Temperature = 0.1f });
        Console.WriteLine(r1.Text);
        Console.WriteLine();

        // Demo 2: High temperature — creative, varied output
        Console.WriteLine("--- Demo 2: Temperature 1.5 (creative) ---");
        var r2 = await client.GetResponseAsync(prompt, new ChatOptions { Temperature = 1.5f });
        Console.WriteLine(r2.Text);
        Console.WriteLine();

        // Demo 3: MaxOutputTokens — force a very short answer
        Console.WriteLine("--- Demo 3: MaxOutputTokens = 15 (truncated) ---");
        var r3 = await client.GetResponseAsync(
            "Describe the entire history of computing.",
            new ChatOptions { MaxOutputTokens = 15 });
        Console.WriteLine(r3.Text);
        Console.WriteLine();

        // Demo 4: ConfigureOptions via builder — default Temperature applied globally
        Console.WriteLine("--- Demo 4: ConfigureOptions via Builder (default Temperature = 0.2) ---");
        IChatClient configured = new ChatClientBuilder(
                new OpenAIClient(apiKey).GetChatClient("gpt-4o-mini").AsIChatClient())
            .ConfigureOptions(o => o.Temperature ??= 0.2f)
            .Build();

        var r4 = await configured.GetResponseAsync("Name the capital of France.");
        Console.WriteLine(r4.Text);
        Console.WriteLine();
    }
}

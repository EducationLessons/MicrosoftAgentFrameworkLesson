using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using OpenAI;
using System.Diagnostics;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.ChatClient;

/// <summary>
/// Demonstrates DistributedCachingChatClient with in-memory cache.
/// Repeated identical prompts are served from cache — no API call made.
/// Scenario: IT FAQ where users often ask the same questions.
/// </summary>
public static class CachingDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("Set OPEN_AI_KEY environment variable.");

        IDistributedCache cache = new MemoryDistributedCache(
            Options.Create(new MemoryDistributedCacheOptions()));

        IChatClient client = new ChatClientBuilder(
                new OpenAIClient(apiKey).GetChatClient("gpt-4o-mini").AsIChatClient())
            .UseDistributedCache(cache)
            .Build();

        Console.WriteLine("====== IChatClient — Cache Responses ======\n");
        Console.WriteLine("Duplicate prompts are served from cache (much faster).\n");

        string[] questions =
        [
            "What is the default port for HTTPS?",
            "What is the default port for HTTPS?",   // cache hit
            "What does DNS stand for?",
            "What does DNS stand for?",               // cache hit
            "What is the default port for HTTPS?"    // cache hit again
        ];

        foreach (var q in questions)
        {
            var sw = Stopwatch.StartNew();
            ChatResponse response = await client.GetResponseAsync(q);
            sw.Stop();

            Console.WriteLine($"Q: {q}");
            Console.WriteLine($"A: {response.Text}");
            Console.WriteLine($"   [{sw.ElapsedMilliseconds} ms]");
            Console.WriteLine();
        }
    }
}

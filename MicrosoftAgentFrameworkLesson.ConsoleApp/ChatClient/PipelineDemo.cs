using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using OpenAI;
using System.Diagnostics;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.ChatClient;

/// <summary>
/// Demonstrates a multi-layer IChatClient pipeline:
/// DistributedCache → FunctionInvocation → OpenAI
/// Scenario: Currency converter assistant.
/// Repeated questions are answered from cache; live rates come from tool calls.
/// </summary>
public static class PipelineDemo
{
    private static string GetExchangeRate(string from, string to)
    {
        var key = $"{from.ToUpperInvariant()}/{to.ToUpperInvariant()}";
        var rates = new Dictionary<string, double>
        {
            ["USD/EUR"] = 0.92,
            ["USD/GBP"] = 0.79,
            ["EUR/USD"] = 1.09,
            ["GBP/USD"] = 1.27
        };
        return rates.TryGetValue(key, out var rate)
            ? $"1 {from.ToUpperInvariant()} = {rate} {to.ToUpperInvariant()}"
            : $"Rate not available for {key}";
    }

    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("Set OPEN_AI_KEY environment variable.");

        IDistributedCache cache = new MemoryDistributedCache(
            Options.Create(new MemoryDistributedCacheOptions()));

        // Pipeline: Cache → FunctionInvocation → OpenAI
        IChatClient client = new ChatClientBuilder(
                new OpenAIClient(apiKey).GetChatClient("gpt-4o-mini").AsIChatClient())
            .UseDistributedCache(cache)
            .UseFunctionInvocation()
            .Build();

        var options = new ChatOptions
        {
            Tools =
            [
                AIFunctionFactory.Create(
                    GetExchangeRate,
                    "GetExchangeRate",
                    "Returns the exchange rate between two currencies (e.g. from=USD, to=EUR)")
            ]
        };

        Console.WriteLine("====== IChatClient — Functionality Pipeline ======\n");
        Console.WriteLine("Pipeline layers: DistributedCache → FunctionInvocation → OpenAI\n");

        string[] queries =
        [
            "What is the USD to EUR rate?",
            "How many euros will I get for 200 US dollars?",
            "What is the USD to EUR rate?"    // served from cache
        ];

        foreach (var q in queries)
        {
            var sw = Stopwatch.StartNew();
            ChatResponse response = await client.GetResponseAsync(q, options);
            sw.Stop();

            Console.WriteLine($"Q: {q}");
            Console.WriteLine($"A: {response.Text}");
            Console.WriteLine($"   [{sw.ElapsedMilliseconds} ms]");
            Console.WriteLine();
        }
    }
}

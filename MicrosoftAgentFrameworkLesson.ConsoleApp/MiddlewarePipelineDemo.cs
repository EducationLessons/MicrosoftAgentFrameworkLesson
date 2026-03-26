using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

// ── Custom Middleware: Request Timing ─────────────────────

public sealed class TimingChatClient : DelegatingChatClient
{
    public TimingChatClient(IChatClient innerClient) : base(innerClient) { }

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        sw.Stop();
        Console.WriteLine($"  [Timer] Response completed in {sw.ElapsedMilliseconds} ms");
        return response;
    }

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        await foreach (var update in base.GetStreamingResponseAsync(
            messages, options, cancellationToken))
        {
            yield return update;
        }
        sw.Stop();
        Console.WriteLine($"\n  [Timer] Streaming completed in {sw.ElapsedMilliseconds} ms");
    }
}

// ── Extension method for the custom middleware ────────────

public static class TimingExtensions
{
    public static ChatClientBuilder UseTiming(this ChatClientBuilder builder)
    {
        return builder.Use(innerClient => new TimingChatClient(innerClient));
    }
}

// ── Demo class ───────────────────────────────────────────

public static class MiddlewarePipelineDemo
{
    public static async Task RunAsync()
    {
        // 1. Retrieve API key
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Please set the OPEN_AI_KEY environment variable.");
            return;
        }

        // Base client factory — reused across parts
        IChatClient CreateBaseClient() => new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        // ══════════════════════════════════════════════
        // PART 1 — ChatClientBuilder Pattern
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 1: ChatClientBuilder Pattern ═══\n");

        IChatClient simpleClient = CreateBaseClient()
            .AsBuilder()   // Start building the pipeline
            .Build();      // No middleware — passes straight through

        var response = await simpleClient.GetResponseAsync(
            "Give me a one-sentence description of how to make pancakes.");
        Console.WriteLine(response.Text);

        // ══════════════════════════════════════════════
        // PART 2 — Caching Responses
        // ══════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 2: Caching Responses ═══\n");

        var cache = new MemoryDistributedCache(
            Options.Create(new MemoryDistributedCacheOptions()));

        IChatClient cachedClient = CreateBaseClient()
            .AsBuilder()
            .UseDistributedCache(cache)
            .Build();

        // Same prompt sent three times — second and third hit the cache
        string[] prompts =
        [
            "Name three Italian pasta shapes.",
            "What spice gives curry its yellow color?",
            "Name three Italian pasta shapes."   // duplicate — cached
        ];

        foreach (var prompt in prompts)
        {
            var sw = Stopwatch.StartNew();
            var cached = await cachedClient.GetResponseAsync(prompt);
            sw.Stop();
            Console.WriteLine($"  [{sw.ElapsedMilliseconds,5} ms] {prompt}");
            Console.WriteLine($"           → {cached.Text}\n");
        }

        // ══════════════════════════════════════════════
        // PART 3 — Logging Middleware
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 3: Logging Middleware ═══\n");

        var loggerFactory = LoggerFactory.Create(builder =>
            builder.AddConsole().SetMinimumLevel(LogLevel.Debug));

        IChatClient loggedClient = CreateBaseClient()
            .AsBuilder()
            .UseLogging(loggerFactory)
            .Build();

        response = await loggedClient.GetResponseAsync(
            "What temperature should I bake sourdough bread at?");
        Console.WriteLine($"\n  Answer: {response.Text}");

        // ══════════════════════════════════════════════
        // PART 4 — Configuring Default Options
        // ══════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 4: ConfigureOptions — Defaults ═══\n");

        IChatClient configuredClient = CreateBaseClient()
            .AsBuilder()
            .ConfigureOptions(options =>
            {
                options.Temperature = 0.2f;        // low creativity — factual answers
                options.MaxOutputTokens = 150;     // keep answers short
            })
            .Build();

        // Uses the defaults (low temperature, 150 tokens)
        response = await configuredClient.GetResponseAsync(
            "List five essential kitchen tools for a beginner cook.");
        Console.WriteLine($"  Default (T=0.2, 150 tokens):\n  {response.Text}\n");

        // Override for a specific request — high creativity for a recipe idea
        response = await configuredClient.GetResponseAsync(
            "Invent a creative fusion dessert combining Japanese and Mexican cuisine.",
            new ChatOptions { Temperature = 1.0f, MaxOutputTokens = 300 });
        Console.WriteLine($"  Override (T=1.0, 300 tokens):\n  {response.Text}");

        // ══════════════════════════════════════════════
        // PART 5 — Inline Custom Middleware
        // ══════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 5: Inline Custom Middleware ═══\n");

        var requestCount = 0;

        IChatClient countingClient = CreateBaseClient()
            .AsBuilder()
            .Use(async (messages, options, next, cancellation) =>
            {
                var current = Interlocked.Increment(ref requestCount);
                Console.WriteLine($"  [Counter] Request #{current} — " +
                                  $"{messages.Count()} message(s)");

                await next(messages, options, cancellation);

                Console.WriteLine($"  [Counter] Request #{current} completed");
            })
            .Build();

        await countingClient.GetResponseAsync("How do I julienne carrots?");
        await countingClient.GetResponseAsync("What is blanching?");
        await countingClient.GetResponseAsync("How long do I boil eggs for?");

        Console.WriteLine($"\n  Total requests made: {requestCount}");

        // ══════════════════════════════════════════════
        // PART 6 — Custom DelegatingChatClient
        // ══════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 6: Custom DelegatingChatClient (Timing) ═══\n");

        IChatClient timedClient = CreateBaseClient()
            .AsBuilder()
            .UseTiming()   // Our custom extension method
            .Build();

        response = await timedClient.GetResponseAsync(
            "Explain the Maillard reaction in cooking in two sentences.");
        Console.WriteLine($"  Answer: {response.Text}\n");

        // Streaming also gets timed
        Console.Write("  Streaming: ");
        await foreach (var update in timedClient.GetStreamingResponseAsync(
            "Give me a quick recipe for garlic butter shrimp."))
        {
            Console.Write(update.Text);
        }

        // ══════════════════════════════════════════════
        // PART 7 — Combined Pipeline
        // ══════════════════════════════════════════════
        Console.WriteLine("\n\n═══ Part 7: Combined Middleware Pipeline ═══\n");

        var combinedCache = new MemoryDistributedCache(
            Options.Create(new MemoryDistributedCacheOptions()));

        IChatClient fullPipeline = CreateBaseClient()
            .AsBuilder()
            .ConfigureOptions(opts =>
            {
                opts.Temperature = 0.5f;
                opts.MaxOutputTokens = 200;
            })
            .UseDistributedCache(combinedCache) // Check cache first
            .UseTiming()                         // Measure response time
            .Build();

        // Request → ConfigureOptions → Cache Check → Timer → AI Model
        Console.WriteLine("  First call (hits the API):");
        response = await fullPipeline.GetResponseAsync(
            "What are the five French mother sauces?");
        Console.WriteLine($"  {response.Text}\n");

        Console.WriteLine("  Second call (same prompt — served from cache):");
        response = await fullPipeline.GetResponseAsync(
            "What are the five French mother sauces?");
        Console.WriteLine($"  {response.Text}");
    }
}

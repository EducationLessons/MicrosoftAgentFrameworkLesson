using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Embeddings;

/// <summary>
/// Custom middleware built on DelegatingEmbeddingGenerator.
/// Logs every generation request: input count, vector dimensions, and elapsed time.
/// </summary>
public sealed class LoggingEmbeddingGenerator(
    IEmbeddingGenerator<string, Embedding<float>> inner)
    : DelegatingEmbeddingGenerator<string, Embedding<float>>(inner)
{
    private int _batchNumber;

    public override async Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
        IEnumerable<string> values,
        EmbeddingGenerationOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var list = values.ToList();
        int id = Interlocked.Increment(ref _batchNumber);

        Console.WriteLine($"  [EMB #{id}] Generating {list.Count} embedding(s)...");
        foreach (var v in list)
            Console.WriteLine($"  [EMB #{id}]   \"{v}\"");

        var started = DateTime.UtcNow;
        GeneratedEmbeddings<Embedding<float>> result =
            await base.GenerateAsync(list, options, cancellationToken);
        var ms = (DateTime.UtcNow - started).TotalMilliseconds;

        Console.WriteLine($"  [EMB #{id}] Done — {result.Count} vector(s), " +
                          $"dims={result[0].Vector.Length}, elapsed={ms:F0} ms");
        return result;
    }
}

/// <summary>
/// Demonstrates DelegatingEmbeddingGenerator custom middleware.
/// Scenario: E-commerce product tagging with audit logging.
/// </summary>
public static class EmbeddingMiddlewareDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("Set OPEN_AI_KEY environment variable.");

        IEmbeddingGenerator<string, Embedding<float>> rawGenerator =
            new OpenAIClient(apiKey)
                .GetEmbeddingClient("text-embedding-3-small")
                .AsIEmbeddingGenerator();

        // Wrap with logging middleware
        IEmbeddingGenerator<string, Embedding<float>> generator =
            new LoggingEmbeddingGenerator(rawGenerator);

        Console.WriteLine("====== IEmbeddingGenerator — Custom Middleware (DelegatingEmbeddingGenerator) ======\n");

        // Batch 1: product names
        Console.WriteLine("--- Batch 1: Product Names ---");
        await generator.GenerateAsync(["Wireless Headphones", "Mechanical Keyboard"]);
        Console.WriteLine();

        // Batch 2: single item via helper
        Console.WriteLine("--- Batch 2: Single Item ---");
        await generator.GenerateVectorAsync("USB-C Docking Station");
        Console.WriteLine();

        // Batch 3: categories
        Console.WriteLine("--- Batch 3: Categories ---");
        await generator.GenerateAsync(["Audio & Video", "Computing", "Accessories"]);
        Console.WriteLine();
    }
}

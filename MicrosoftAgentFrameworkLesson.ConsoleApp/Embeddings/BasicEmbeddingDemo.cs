using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Embeddings;

/// <summary>
/// Demonstrates IEmbeddingGenerator: GenerateAsync (batch) and GenerateVectorAsync (single).
/// Scenario: Tagging job descriptions with vector embeddings.
/// </summary>
public static class BasicEmbeddingDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("Set OPEN_AI_KEY environment variable.");

        IEmbeddingGenerator<string, Embedding<float>> generator =
            new OpenAIClient(apiKey)
                .GetEmbeddingClient("text-embedding-3-small")
                .AsIEmbeddingGenerator();

        Console.WriteLine("====== IEmbeddingGenerator — Basic Embedding Generation ======\n");

        // Demo 1: Batch generation — multiple inputs at once
        Console.WriteLine("--- Demo 1: Batch Generation (GenerateAsync) ---");
        string[] jobTitles =
        [
            "Senior Software Engineer",
            "Marketing Manager",
            "Data Scientist"
        ];

        GeneratedEmbeddings<Embedding<float>> embeddings =
            await generator.GenerateAsync(jobTitles);

        for (int i = 0; i < jobTitles.Length; i++)
        {
            float[] vec = embeddings[i].Vector.ToArray();
            Console.WriteLine($"  \"{jobTitles[i]}\"");
            Console.WriteLine($"    Dimensions : {vec.Length}");
            Console.WriteLine($"    First 4    : [{string.Join(", ", vec.Take(4).Select(v => v.ToString("F4")))}]");
            Console.WriteLine();
        }

        // Demo 2: Single input — convenience method
        Console.WriteLine("--- Demo 2: Single Input (GenerateVectorAsync) ---");
        ReadOnlyMemory<float> vector =
            await generator.GenerateVectorAsync("Cloud Infrastructure Architect");

        Console.WriteLine($"  \"Cloud Infrastructure Architect\"");
        Console.WriteLine($"    Dimensions : {vector.Length}");
        Console.WriteLine($"    First 4    : [{string.Join(", ", vector.Span.ToArray().Take(4).Select(v => v.ToString("F4")))}]");
        Console.WriteLine();
    }
}

using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

// ── Data model stored in the vector store ────────────────

public class KnowledgeArticle
{
    [VectorStoreKey]
    public int Id { get; set; }

    [VectorStoreData]
    public string Title { get; set; } = string.Empty;

    [VectorStoreData]
    public string Summary { get; set; } = string.Empty;

    [VectorStoreData]
    public string Category { get; set; } = string.Empty;

    [VectorStoreVector(1536)]
    public ReadOnlyMemory<float> Embedding { get; set; }
}

// ── Demo class ───────────────────────────────────────────

public static class EmbeddingsSemanticSearchDemo
{
    // Consulting firm knowledge base — articles without embeddings yet
    private static readonly (int Id, string Title, string Summary, string Category)[] ArticleData =
    [
        (1,
            "Introduction to CQRS Pattern",
            "Command Query Responsibility Segregation separates read and write operations into distinct models, improving scalability and maintainability in complex business domains.",
            "Architecture"),
        (2,
            "Event Sourcing in Distributed Systems",
            "Event sourcing stores every change as an immutable event rather than overwriting state, enabling complete audit trails, temporal queries, and full event replay.",
            "Architecture"),
        (3,
            "Designing RESTful HTTP APIs",
            "Effective REST API design covers resource naming conventions, HTTP verb semantics, status code usage, pagination strategies, and versioning for long-lived interfaces.",
            "API Design"),
        (4,
            "PostgreSQL Index Optimization",
            "Choosing the right index type — B-tree, GiST, GIN, or BRIN — and reading query plans can dramatically cut execution time and improve database throughput.",
            "Database"),
        (5,
            "GitHub Actions CI/CD Pipelines",
            "Automating build, test, and deployment pipelines with GitHub Actions reduces human error and increases delivery frequency, enabling trunk-based development at scale.",
            "DevOps"),
        (6,
            "Domain-Driven Design Aggregates",
            "Aggregates are transactional consistency boundaries that group related entities under a single aggregate root, enforcing business invariants and isolating domain logic.",
            "Architecture"),
        (7,
            "Kubernetes Horizontal Pod Autoscaling",
            "HPA automatically adjusts pod replica counts based on real-time CPU utilization or custom Prometheus metrics so services scale to meet unpredictable traffic demand.",
            "DevOps"),
        (8,
            "OAuth 2.0 and Token-Based Authorization",
            "OAuth 2.0 delegates limited resource access through short-lived access tokens and refresh tokens, decoupling identity from API security without sharing passwords.",
            "Security"),
    ];

    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Please set the OPEN_AI_KEY environment variable.");
            return;
        }

        // Create the embedding generator using the OpenAI text-embedding-3-small model
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
            new OpenAIClient(apiKey)
                .GetEmbeddingClient("text-embedding-3-small")
                .AsIEmbeddingGenerator();

        // ══════════════════════════════════════════════
        // PART 1 — Generate Embeddings for All Articles
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 1: Generating Embeddings ═══\n");

        var summaries = ArticleData.Select(a => a.Summary).ToArray();
        var embeddings = await embeddingGenerator.GenerateAsync(summaries);

        Console.WriteLine($"Generated {embeddings.Count} embeddings from article summaries.");
        Console.WriteLine($"Each embedding vector has {embeddings[0].Vector.Length} dimensions.\n");

        // ══════════════════════════════════════════════
        // PART 2 — Manual Cosine Similarity Search
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 2: Cosine Similarity Search ═══\n");

        const string consultantQuery =
            "how to separate reading data from writing data in large applications";

        Console.WriteLine($"Consultant query: \"{consultantQuery}\"\n");

        var queryVector = await embeddingGenerator.GenerateVectorAsync(consultantQuery);

        var ranked = ArticleData
            .Zip(embeddings)
            .Select(pair => (Article: pair.First, Score: CosineSimilarity(queryVector, pair.Second.Vector)))
            .OrderByDescending(r => r.Score)
            .ToList();

        Console.WriteLine("Top 3 matches:");
        foreach (var (article, score) in ranked.Take(3))
        {
            Console.WriteLine($"  [{score:F3}] {article.Title}  ({article.Category})");
        }

        // ══════════════════════════════════════════════
        // PART 3 — InMemoryVectorStore Semantic Search
        // ══════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 3: InMemoryVectorStore Search ═══\n");

        var vectorStore = new InMemoryVectorStore();
        var collection = vectorStore.GetCollection<int, KnowledgeArticle>("articles");
        await collection.EnsureCollectionExistsAsync();

        // Populate the store with articles + their pre-computed embeddings
        for (int i = 0; i < ArticleData.Length; i++)
        {
            var (id, title, summary, category) = ArticleData[i];
            await collection.UpsertAsync(new KnowledgeArticle
            {
                Id       = id,
                Title    = title,
                Summary  = summary,
                Category = category,
                Embedding = embeddings[i].Vector,
            });
        }

        Console.WriteLine("Knowledge base indexed. Running consultant queries...\n");

        string[] queries =
        [
            "automating software delivery and reducing manual deployments",
            "protecting APIs from unauthorized access using tokens",
            "speeding up slow database queries with better indexing",
        ];

        foreach (var query in queries)
        {
            var qVector = await embeddingGenerator.GenerateVectorAsync(query);
            var results = collection.SearchAsync(qVector, top: 2);

            Console.WriteLine($"Query: \"{query}\"");
            await foreach (var hit in results)
            {
                Console.WriteLine($"  [{hit.Score:F3}] {hit.Record.Title}  ({hit.Record.Category})");
            }
            Console.WriteLine();
        }
    }

    // ── Cosine similarity helper ──────────────────────────

    private static float CosineSimilarity(ReadOnlyMemory<float> a, ReadOnlyMemory<float> b)
    {
        var spanA = a.Span;
        var spanB = b.Span;

        float dot = 0, normA = 0, normB = 0;
        for (int i = 0; i < spanA.Length; i++)
        {
            dot   += spanA[i] * spanB[i];
            normA += spanA[i] * spanA[i];
            normB += spanB[i] * spanB[i];
        }

        return dot / (MathF.Sqrt(normA) * MathF.Sqrt(normB));
    }
}

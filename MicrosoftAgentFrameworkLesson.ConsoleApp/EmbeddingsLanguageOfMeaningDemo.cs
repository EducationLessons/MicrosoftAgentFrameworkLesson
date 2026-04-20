using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

// ── Vector-store record for a wildlife species ─────────────

public class SpeciesRecord
{
    [VectorStoreKey]
    public int Id { get; set; }

    [VectorStoreData]
    public string CommonName { get; set; } = string.Empty;

    [VectorStoreData]
    public string Habitat { get; set; } = string.Empty;

    [VectorStoreData]
    public string FieldNote { get; set; } = string.Empty;

    [VectorStoreVector(1536)]
    public ReadOnlyMemory<float> Embedding { get; set; }
}

// ── Demo class ────────────────────────────────────────────

public static class EmbeddingsLanguageOfMeaningDemo
{
    // A wildlife sanctuary field guide — raw non-numeric text about animals and fruits
    private static readonly (int Id, string CommonName, string Habitat, string FieldNote)[] SpeciesCatalog =
    [
        (1, "Snow Leopard", "Himalayan Mountains",
            "Elusive big cat with thick smoky-grey fur that stalks blue sheep across cold alpine cliffs at high altitude."),
        (2, "Arctic Fox", "Tundra",
            "Small fluffy carnivore whose white winter coat helps it hunt lemmings and voles on the frozen polar plains."),
        (3, "Bengal Tiger", "Mangrove Forests",
            "Massive striped predator that swims between muddy tidal channels and ambushes deer in humid subtropical jungle."),
        (4, "Giant Panda", "Bamboo Forest",
            "Black-and-white bear that spends most of the day chewing bamboo shoots on cool misty mountain slopes in China."),
        (5, "Mango Tree", "Tropical Orchards",
            "Evergreen fruit tree that produces sweet orange pulpy drupes rich in vitamin C during the hot monsoon season."),
        (6, "Pineapple Plant", "Tropical Plantations",
            "Low spiky bromeliad that bears a single golden fruit with tough diamond-patterned skin and tangy juicy flesh."),
        (7, "Banana Palm", "Humid Lowlands",
            "Fast-growing herbaceous plant whose drooping bunches of soft yellow fruit ripen over many weeks in warm climates."),
        (8, "Strawberry Patch", "Temperate Gardens",
            "Low creeping plant that produces small heart-shaped red berries with tiny yellow seeds on their shiny surface."),
    ];

    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Please set the OPEN_AI_KEY environment variable.");
            return;
        }

        // Embedding generator — turns raw text into numeric vectors
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
            new OpenAIClient(apiKey)
                .GetEmbeddingClient("text-embedding-3-small")
                .AsIEmbeddingGenerator();

        // ══════════════════════════════════════════════
        // PART 1 — Turn Non-Numeric Text Into Vectors
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 1: Text → Numeric Vectors ═══\n");

        var fieldNotes = SpeciesCatalog.Select(s => s.FieldNote).ToArray();
        var vectors = await embeddingGenerator.GenerateAsync(fieldNotes);

        Console.WriteLine($"Generated {vectors.Count} embedding vectors.");
        Console.WriteLine($"Each vector has {vectors[0].Vector.Length} dimensions.");
        Console.WriteLine("First 6 numbers of the Snow Leopard vector:");
        var preview = vectors[0].Vector.Span;
        Console.Write("  [");
        for (int i = 0; i < 6; i++) Console.Write($"{preview[i]:F4}{(i < 5 ? ", " : "")}");
        Console.WriteLine(", ...]\n");

        // ══════════════════════════════════════════════
        // PART 2 — Semantic Relationships (Animals vs Fruits)
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 2: Semantic Distance Between Entries ═══\n");

        // Pick three reference entries: 2 animals + 1 fruit
        var snowLeopard  = vectors[0].Vector; // Snow Leopard
        var arcticFox    = vectors[1].Vector; // Arctic Fox
        var mangoTree    = vectors[4].Vector; // Mango Tree

        float animalsSim = CosineSimilarity(snowLeopard, arcticFox);
        float crossSim   = CosineSimilarity(snowLeopard, mangoTree);

        Console.WriteLine($"Similarity (Snow Leopard ↔ Arctic Fox) : {animalsSim:F3}");
        Console.WriteLine($"Similarity (Snow Leopard ↔ Mango Tree) : {crossSim:F3}");
        Console.WriteLine(animalsSim > crossSim
            ? "→ Animal vectors cluster closer together than the animal-vs-fruit pair.\n"
            : "→ Unexpected: cross-category pair was closer.\n");

        // ══════════════════════════════════════════════
        // PART 3 — Store Vectors in an In-Memory Vector DB
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 3: Long-Term Semantic Memory ═══\n");

        var vectorStore = new InMemoryVectorStore();
        var collection  = vectorStore.GetCollection<int, SpeciesRecord>("species");
        await collection.EnsureCollectionExistsAsync();

        for (int i = 0; i < SpeciesCatalog.Length; i++)
        {
            var (id, common, habitat, note) = SpeciesCatalog[i];
            await collection.UpsertAsync(new SpeciesRecord
            {
                Id         = id,
                CommonName = common,
                Habitat    = habitat,
                FieldNote  = note,
                Embedding  = vectors[i].Vector,
            });
        }

        Console.WriteLine($"Indexed {SpeciesCatalog.Length} species in the vector store.\n");

        // ══════════════════════════════════════════════
        // PART 4 — Semantic Search Over the Field Guide
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 4: Semantic Search ═══\n");

        string[] naturalLanguageQueries =
        [
            "a predator that lives where it is very cold",
            "a sweet tropical fruit you can peel",
            "a camouflaged hunter in freezing terrain",
        ];

        foreach (var query in naturalLanguageQueries)
        {
            var queryVector = await embeddingGenerator.GenerateVectorAsync(query);
            var hits        = collection.SearchAsync(queryVector, top: 2);

            Console.WriteLine($"Query: \"{query}\"");
            await foreach (var hit in hits)
            {
                Console.WriteLine($"  [{hit.Score:F3}] {hit.Record.CommonName}  ({hit.Record.Habitat})");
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

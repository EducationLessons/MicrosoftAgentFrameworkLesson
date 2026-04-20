using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.ML.Tokenizers;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

// ── Vector-store record for an ingested tasting-note chunk ──

public class TastingNoteChunk
{
    [VectorStoreKey]
    public string ChunkId { get; set; } = string.Empty;

    [VectorStoreData(IsIndexed = true)]
    public string Region { get; set; } = string.Empty;

    [VectorStoreData]
    public string SourceNote { get; set; } = string.Empty;

    [VectorStoreData]
    public string Heading { get; set; } = string.Empty;

    [VectorStoreData]
    public string Content { get; set; } = string.Empty;

    [VectorStoreData]
    public int TokenCount { get; set; }

    [VectorStoreVector(1536)]
    public ReadOnlyMemory<float> ContentVector { get; set; }
}

// ── A minimal document model, mimicking IngestionDocument ───

public record SommelierDocument(string NoteId, string Region, string Markdown);

public record SommelierChunk(string ChunkId, string NoteId, string Region, string Heading, string Content);

// ── Demo class ─────────────────────────────────────────────

public static class DataIngestionSommelierDemo
{
    // Raw "extracted" tasting notes — simulates what a DocumentReader would produce.
    private static readonly SommelierDocument[] TastingNotes =
    [
        new("N-001", "Bordeaux",
            """
            # Château Lune Rouge 2019

            ## Appearance
            Deep ruby core with a slowly fading garnet rim. Legs cling to the glass, hinting at elevated alcohol and glycerol.

            ## Nose
            Cassis, graphite pencil shavings, cedar cigar box, and a faint violet perfume emerge after a ten-minute swirl.

            ## Palate
            Firm but polished tannins frame layers of blackcurrant, dried tobacco, and a whisper of forest floor. The finish is long with a mineral, iron-tinged echo.

            ## Pairing
            Pair with dry-aged ribeye, wild mushroom risotto, or aged Comté cheese.
            """),

        new("N-002", "Burgundy",
            """
            # Domaine Soleil Clos Céleste 2020

            ## Appearance
            Pale cherry with subtle amber tints at the meniscus, typical of mature Pinot Noir from limestone soils.

            ## Nose
            Wild strawberry, crushed raspberry leaf, damp autumn earth, and a late-arriving note of rose petal and star anise.

            ## Palate
            Silken, almost weightless entry expands into a fine-grained tannin matrix. Red cherry and pomegranate linger alongside gentle acidity that keeps each sip fresh.

            ## Pairing
            Roast duck breast, coq au vin, or a salt-baked beetroot salad.
            """),

        new("N-003", "Tuscany",
            """
            # Tenuta Sangiovese Passaggio 2018

            ## Appearance
            Translucent ruby with tile-red reflections — classic Sangiovese clarity.

            ## Nose
            Sour cherry, sun-warmed tomato leaf, dried oregano, and a whiff of leather saddle from extended bottle age.

            ## Palate
            Bright, mouth-watering acidity drives flavors of morello cherry and balsamic fig. The tannin is dusty yet structured, finishing on a savory, almost espresso-like note.

            ## Pairing
            Bistecca alla Fiorentina, pappardelle with wild boar ragù, or pecorino drizzled with chestnut honey.
            """),

        new("N-004", "Napa Valley",
            """
            # Stonehaven Ridge Cabernet 2021

            ## Appearance
            Inky purple-black with a reluctant, slow-moving rim. Dense staining on the glass.

            ## Nose
            Ripe blackberry jam, vanilla bean, toasted coconut from new American oak, and a mocha-dusted edge.

            ## Palate
            Plush, full-bodied entry coated with sweet black fruit, cocoa nib, and clove. Tannins are generous but well integrated, and the finish warms with a hint of cedar.

            ## Pairing
            Charred bone-in tomahawk, smoked brisket, or dark-chocolate ganache tart.
            """),
    ];

    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Please set the OPEN_AI_KEY environment variable.");
            return;
        }

        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
            new OpenAIClient(new ApiKeyCredential(apiKey))
                .GetEmbeddingClient("text-embedding-3-small")
                .AsIEmbeddingGenerator();

        // The same tokenizer family the real IngestionChunkerOptions uses.
        Tokenizer tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o-mini");

        // ══════════════════════════════════════════════
        // STEP 1 — EXTRACT: load documents (reader stage)
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Step 1: EXTRACT — read raw tasting notes ═══\n");
        foreach (var note in TastingNotes)
        {
            Console.WriteLine($"  • {note.NoteId}  ({note.Region})  — {note.Markdown.Length} chars");
        }
        Console.WriteLine();

        // ══════════════════════════════════════════════
        // STEP 2 — TRANSFORM A: header-based chunking
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Step 2a: TRANSFORM — header-based chunking ═══\n");
        var chunks = new List<SommelierChunk>();
        foreach (var note in TastingNotes)
        {
            chunks.AddRange(SplitByHeaders(note));
        }
        Console.WriteLine($"Produced {chunks.Count} chunks across {TastingNotes.Length} notes.\n");

        // ══════════════════════════════════════════════
        // STEP 2b — TRANSFORM: token-budget filter
        // Drops chunks that exceed the model's context budget.
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Step 2b: TRANSFORM — token-budget filter (max 120 tokens) ═══\n");
        const int maxTokens = 120;
        var sized = new List<(SommelierChunk Chunk, int TokenCount)>();
        foreach (var c in chunks)
        {
            int tokens = tokenizer.CountTokens(c.Content);
            Console.WriteLine($"  [{tokens,3} tokens] {c.NoteId} › {c.Heading}");
            if (tokens <= maxTokens)
            {
                sized.Add((c, tokens));
            }
        }
        Console.WriteLine($"\nKept {sized.Count}/{chunks.Count} chunks within the token budget.\n");

        // ══════════════════════════════════════════════
        // STEP 2c — TRANSFORM: enrichment (tag each chunk)
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Step 2c: TRANSFORM — enrichment (structured tags) ═══\n");
        // A tiny rule-based "enricher" — in production this would be a SummaryEnricher
        // or KeywordEnricher backed by an LLM.
        string Classify(string heading) => heading.ToLowerInvariant() switch
        {
            "appearance" => "visual",
            "nose"       => "aroma",
            "palate"     => "taste",
            "pairing"    => "food-match",
            _            => "general",
        };

        // ══════════════════════════════════════════════
        // STEP 3 — LOAD: embed + upsert into the vector store
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Step 3: LOAD — embed and upsert into vector store ═══\n");

        var vectorStore = new InMemoryVectorStore();
        var collection = vectorStore.GetCollection<string, TastingNoteChunk>("tasting_notes");
        await collection.EnsureCollectionExistsAsync();

        var texts = sized.Select(s => s.Chunk.Content).ToArray();
        var embeddings = await embeddingGenerator.GenerateAsync(texts);

        var records = sized
            .Select((s, i) => new TastingNoteChunk
            {
                ChunkId       = s.Chunk.ChunkId,
                Region        = s.Chunk.Region,
                SourceNote    = s.Chunk.NoteId,
                Heading       = $"{s.Chunk.Heading} ({Classify(s.Chunk.Heading)})",
                Content       = s.Chunk.Content,
                TokenCount    = s.TokenCount,
                ContentVector = embeddings[i].Vector,
            })
            .ToList();

        await collection.UpsertAsync(records);
        Console.WriteLine($"Loaded {records.Count} enriched, embedded chunks into 'tasting_notes'.\n");

        // ══════════════════════════════════════════════
        // STEP 4 — QUERY: run a couple of semantic searches
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Step 4: QUERY — semantic search over ingested chunks ═══\n");

        const string q1 = "what should I eat with a full-bodied oaky red wine?";
        Console.WriteLine($"Question: \"{q1}\"");
        var v1 = await embeddingGenerator.GenerateVectorAsync(q1);
        await foreach (var hit in collection.SearchAsync(v1, top: 3))
        {
            Console.WriteLine($"  [{hit.Score:F3}] {hit.Record.SourceNote} › {hit.Record.Heading}  ({hit.Record.Region})");
        }
        Console.WriteLine();

        const string q2 = "which wine has earthy mushroom and rose aromas?";
        Console.WriteLine($"Question: \"{q2}\"  (filter: Region == \"Burgundy\")");
        var v2 = await embeddingGenerator.GenerateVectorAsync(q2);
        var filtered = collection.SearchAsync(
            v2,
            top: 3,
            new VectorSearchOptions<TastingNoteChunk>
            {
                Filter = c => c.Region == "Burgundy",
            });

        await foreach (var hit in filtered)
        {
            Console.WriteLine($"  [{hit.Score:F3}] {hit.Record.SourceNote} › {hit.Record.Heading}");
        }
    }

    // Very small header splitter: treats every "## Heading" line as the start of a new chunk.
    private static IEnumerable<SommelierChunk> SplitByHeaders(SommelierDocument doc)
    {
        string? currentHeading = null;
        var buffer = new System.Text.StringBuilder();
        int index = 0;

        SommelierChunk? Flush()
        {
            if (currentHeading is null || buffer.Length == 0)
            {
                return null;
            }

            var chunk = new SommelierChunk(
                ChunkId:  $"{doc.NoteId}-{index:000}",
                NoteId:   doc.NoteId,
                Region:   doc.Region,
                Heading:  currentHeading,
                Content:  buffer.ToString().Trim());

            index++;
            buffer.Clear();
            return chunk;
        }

        foreach (var line in doc.Markdown.Split('\n'))
        {
            if (line.StartsWith("## "))
            {
                var done = Flush();
                if (done is not null)
                {
                    yield return done;
                }
                currentHeading = line[3..].Trim();
            }
            else if (!line.StartsWith("# "))
            {
                buffer.AppendLine(line);
            }
        }

        var tail = Flush();
        if (tail is not null)
        {
            yield return tail;
        }
    }
}

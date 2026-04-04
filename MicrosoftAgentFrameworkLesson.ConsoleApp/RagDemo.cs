using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

// ── Data model for the fitness center knowledge base ──────────────────────────

public class FitnessFaq
{
    [VectorStoreKey]
    public string DocId { get; set; } = string.Empty;

    [VectorStoreData]
    public string Title { get; set; } = string.Empty;

    [VectorStoreData]
    public string Content { get; set; } = string.Empty;

    [VectorStoreData]
    public string Category { get; set; } = string.Empty;

    [VectorStoreVector(1536)]
    public ReadOnlyMemory<float> Embedding { get; set; }
}

// ── RAG demo class ────────────────────────────────────────────────────────────

public static class RagDemo
{
    // Fitness center knowledge base — 8 policy and service documents
    private static readonly (string DocId, string Title, string Category, string Content)[] KnowledgeBase =
    [
        ("mbr-001", "Membership Tiers and Pricing", "Membership",
            "We offer three membership tiers. Basic ($29/month) gives access to the gym floor and locker rooms. " +
            "Premium ($49/month) adds unlimited group classes and sauna access. " +
            "Elite ($79/month) includes two personal training sessions per month, monthly nutrition consultations, and priority booking for all facilities."),

        ("mbr-002", "Membership Cancellation Policy", "Membership",
            "Members may cancel at any time by submitting a written request 30 days in advance. " +
            "Monthly contracts require a 30-day notice period. Annual contracts carry a $75 early termination fee if cancelled before the 12-month term ends. " +
            "Freeze options are available for up to 3 continuous months per year at no extra charge."),

        ("mbr-003", "Guest Pass Rules", "Membership",
            "Premium and Elite members may bring one guest per visit, up to 3 times per month at no charge. " +
            "Basic members may purchase day passes for guests at $15 each. " +
            "All guests must sign a liability waiver at the front desk. Guests may not use the sauna, steam room, or reserve group class spots."),

        ("pt-001", "Personal Training Sessions", "Training",
            "Personal training sessions are 60 minutes long and can be booked via the mobile app or at the front desk. " +
            "Sessions must be cancelled at least 24 hours in advance to avoid being charged. " +
            "Each trainer's profile lists their specializations: strength, weight loss, sports rehabilitation, and athletic performance."),

        ("pt-002", "Injury Prevention and Medical Clearance", "Training",
            "All new members receive a complimentary 30-minute orientation with a certified trainer. " +
            "A functional movement screen is recommended before beginning any resistance training program. " +
            "Members recovering from surgery or injury must present a signed physician clearance form before using free weights or resistance machines."),

        ("cls-001", "Group Classes Schedule and Booking", "Classes",
            "Group classes run Monday through Saturday. Available formats include HIIT, yoga, spin, Pilates, and kickboxing. " +
            "Classes can be booked up to 7 days in advance through the member app. " +
            "Waitlists open automatically when classes reach capacity, and spots are assigned as cancellations occur within 2 hours of class start."),

        ("nut-001", "Nutrition Coaching Services", "Nutrition",
            "Elite members receive one 45-minute nutrition consultation per month included in their membership. " +
            "Additional sessions cost $60 each and are available to all membership tiers. " +
            "Our registered dietitians provide personalized meal plans, macro-tracking guidance, and evidence-based supplement recommendations aligned with each member's fitness goals."),

        ("eqp-001", "Equipment Usage and Safety Guidelines", "Facilities",
            "All members must wipe down equipment before and after each use using the provided sanitizing wipes. " +
            "Collars must be used on barbells at all times in the free weight area. Members under 16 must be accompanied by an adult guardian in the weight room. " +
            "Report malfunctioning equipment to the front desk immediately — do not continue to use it. Chalk is permitted only in the designated lifting platform zone."),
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

        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
            openAiClient.GetEmbeddingClient("text-embedding-3-small")
                .AsIEmbeddingGenerator();

        IChatClient chatClient =
            openAiClient.GetChatClient("gpt-4o-mini")
                .AsIChatClient();

        // ── Part 1: Index the Knowledge Base ─────────────────────────────────

        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.WriteLine("  PART 1: Indexing Fitness Center Knowledge Base");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");

        var vectorStore = new InMemoryVectorStore();
        var collection = vectorStore.GetCollection<string, FitnessFaq>("fitness-kb");
        await collection.EnsureCollectionExistsAsync();

        foreach (var doc in KnowledgeBase)
        {
            var embedding = await embeddingGenerator.GenerateVectorAsync(doc.Content);
            await collection.UpsertAsync(new FitnessFaq
            {
                DocId    = doc.DocId,
                Title    = doc.Title,
                Category = doc.Category,
                Content  = doc.Content,
                Embedding = embedding
            });
            Console.WriteLine($"  Indexed: [{doc.Category,-12}] {doc.Title}");
        }

        Console.WriteLine($"\n  Total documents indexed: {KnowledgeBase.Length}\n");

        // ── Part 2: RAG Pipeline (Retrieve → Augment → Generate) ─────────────

        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.WriteLine("  PART 2: Retrieve → Augment → Generate");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");

        string[] memberQuestions =
        [
            "I want to stop my gym membership — what do I need to do?",
            "Can I bring a friend along when I work out?",
            "What nutrition help is available and how much does it cost?",
        ];

        // Local function captures collection, embeddingGenerator, and chatClient via closure
        async Task<string> AskAsync(string question, int topK = 2)
        {
            // 1. RETRIEVE — embed the question and search the knowledge base
            var queryVector = await embeddingGenerator.GenerateVectorAsync(question);
            var hits = collection.SearchAsync(queryVector, top: topK);

            var docs = new List<FitnessFaq>();
            await foreach (var hit in hits)
                docs.Add(hit.Record);

            Console.Write($"  Retrieved: ");
            Console.WriteLine(string.Join(", ", docs.Select(d => d.Title)));

            // 2. AUGMENT — inject the retrieved documents into the prompt
            var contextBlock = string.Join("\n\n", docs.Select(d =>
                $"### {d.Title}\n{d.Content}"));

            var prompt = $"""
                You are a helpful fitness center staff assistant.
                Answer the member's question using ONLY the information provided in the context below.
                If the answer is not covered in the context, respond with:
                "I don't have that information — please ask our front desk team."

                ## Context
                {contextBlock}

                ## Member Question
                {question}
                """;

            // 3. GENERATE — call the chat model with the augmented prompt
            var response = await chatClient.GetResponseAsync(prompt);
            return response.Text;
        }

        foreach (var question in memberQuestions)
        {
            Console.WriteLine($"Question: {question}");
            var answer = await AskAsync(question);
            Console.WriteLine($"Answer:   {answer}");
            Console.WriteLine(new string('─', 55));
        }

        // ── Part 3: Text Chunking for Large Documents ─────────────────────────

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("  PART 3: Chunking Strategy for Large Documents");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");

        const string longHandbookSection =
            "The Fitness Center Employee Handbook covers operational procedures across six sections. " +
            "Section 1 explains shift scheduling, payroll processing, and overtime approval. " +
            "Section 2 outlines member interaction standards, de-escalation techniques, and complaint resolution. " +
            "Section 3 describes equipment maintenance intervals, safety inspection checklists, and vendor contact procedures. " +
            "Section 4 details emergency protocols for fire evacuation, medical incidents, and power outages. " +
            "Section 5 covers hygiene and sanitation standards for every facility area. " +
            "Section 6 defines disciplinary procedures and the performance review cycle for all staff grades.";

        var chunks = ChunkByWords(longHandbookSection, chunkSize: 25, overlap: 5).ToList();

        Console.WriteLine($"  Document word count : {longHandbookSection.Split(' ').Length}");
        Console.WriteLine($"  Chunk size          : 25 words  |  Overlap: 5 words");
        Console.WriteLine($"  Chunks produced     : {chunks.Count}\n");

        for (int i = 0; i < chunks.Count; i++)
            Console.WriteLine($"  Chunk {i + 1,2}: \"{chunks[i].Trim()}\"");

        Console.WriteLine();
    }

    private static IEnumerable<string> ChunkByWords(string text, int chunkSize, int overlap)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var step  = chunkSize - overlap;
        for (int i = 0; i < words.Length; i += step)
        {
            var chunk = string.Join(" ", words.Skip(i).Take(chunkSize));
            if (!string.IsNullOrWhiteSpace(chunk))
                yield return chunk;
        }
    }
}

using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

/// <summary>
/// Lesson 4 — Vision and Document Understanding
/// Domain: Civil Infrastructure Asset Assessment
///
/// An engineering consultancy uses AI vision to inspect bridges, towers, and
/// other public structures from field photographs.  Patterns covered:
///   Part 1 — Analyse a single image loaded from a public URL
///   Part 2 — Extract structured JSON data from an image
///   Part 3 — Compare two structures supplied in the same request
///   Part 4 — Maintain a multi-turn conversation about one structure (AssetAdvisor)
/// </summary>
public static class VisionDocumentDemo
{
    // Stable Wikimedia Commons images used as stand-ins for field photographs
    private const string BridgePhotoUrl =
        "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0c/GoldenGateBridge-001.jpg/1200px-GoldenGateBridge-001.jpg";

    private const string TowerPhotoUrl =
        "https://upload.wikimedia.org/wikipedia/commons/a/a8/Tour_Eiffel_Wikimedia_Commons.jpg";

    // DataContent requires raw bytes + MIME type; it does not accept https:// URIs.
    // Wikimedia requires a User-Agent header; without it the server returns 403.
    private static async Task<DataContent> FetchImageAsync(HttpClient http, string url)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (compatible; LessonBot/1.0)");
        var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync();
        return new DataContent(bytes, "image/jpeg");
    }

    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                     ?? throw new InvalidOperationException("OPEN_AI_KEY environment variable is not set.");

        IChatClient chatClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        using var http = new HttpClient();

        // Pre-fetch images once so each demo part can reuse the bytes
        Console.WriteLine("Fetching field photographs...");
        var bridgePhoto = await FetchImageAsync(http, BridgePhotoUrl);
        var towerPhoto  = await FetchImageAsync(http, TowerPhotoUrl);
        Console.WriteLine("Photos ready.\n");

        // ── Part 1: Basic image recognition from bytes ────────────────────
        Console.WriteLine("═══════════════════════════════════════════════════");
        Console.WriteLine("PART 1 — Single-Image Structural Analysis");
        Console.WriteLine("═══════════════════════════════════════════════════\n");
        await AnalyzeStructureAsync(chatClient, bridgePhoto);

        // ── Part 2: Structured JSON extraction from image ─────────────────
        Console.WriteLine("\n═══════════════════════════════════════════════════");
        Console.WriteLine("PART 2 — Asset Record Extraction (JSON)");
        Console.WriteLine("═══════════════════════════════════════════════════\n");
        await ExtractAssetRecordAsync(chatClient, bridgePhoto);

        // ── Part 3: Multi-image comparison ────────────────────────────────
        Console.WriteLine("\n═══════════════════════════════════════════════════");
        Console.WriteLine("PART 3 — Comparative Structural Analysis");
        Console.WriteLine("═══════════════════════════════════════════════════\n");
        await CompareStructuresAsync(chatClient, bridgePhoto, towerPhoto);

        // ── Part 4: Conversational asset Q&A ─────────────────────────────
        Console.WriteLine("\n═══════════════════════════════════════════════════");
        Console.WriteLine("PART 4 — Conversational Asset Advisory Session");
        Console.WriteLine("═══════════════════════════════════════════════════\n");
        await RunAdvisorySessionAsync(chatClient, bridgePhoto);
    }

    // Part 1 ── Describe a structure from a single photo (bytes)
    private static async Task AnalyzeStructureAsync(IChatClient chatClient, DataContent photo)
    {

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                "You are a licensed civil engineer specialising in infrastructure inspections. " +
                "Provide concise, professional assessments based on photographs."),
            new(ChatRole.User, new AIContent[]
            {
                new TextContent(
                    "Identify this structure and provide a brief assessment covering: " +
                    "structure type, approximate construction era, primary materials, " +
                    "and any immediately visible maintenance concerns."),
                photo
            })
        };

        var response = await chatClient.GetResponseAsync(messages);
        Console.WriteLine($"Field Inspection Report:\n{response.Text}");
    }

    // Part 2 ── Extract a structured asset record as JSON from an image
    private static async Task ExtractAssetRecordAsync(IChatClient chatClient, DataContent photo)
    {

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                "You are an asset data-capture tool. " +
                "Respond with valid JSON only — no markdown, no extra explanation."),
            new(ChatRole.User, new AIContent[]
            {
                new TextContent("""
                    Analyse this infrastructure image and return exactly this JSON shape:
                    {
                      "asset_type": "bridge|building|road|tunnel|dam|other",
                      "structure_name": "name or 'Unknown'",
                      "estimated_year_built": "year or decade",
                      "primary_material": "steel|concrete|masonry|timber|composite",
                      "span_count_or_floors": 0,
                      "condition_rating": "excellent|good|fair|poor|critical",
                      "risk_flags": ["flag1", "flag2"]
                    }
                    """),
                photo
            })
        };

        var response = await chatClient.GetResponseAsync(messages);
        Console.WriteLine($"Asset Record:\n{response.Text}");
    }

    // Part 3 ── Send two images in one message for side-by-side comparison
    private static async Task CompareStructuresAsync(IChatClient chatClient, DataContent bridge, DataContent tower)
    {

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, "You are a comparative structures analyst. Be factual and concise."),
            new(ChatRole.User, new AIContent[]
            {
                new TextContent(
                    "You are looking at two iconic engineering structures. " +
                    "Compare them across four dimensions — " +
                    "use one sentence per dimension per structure: " +
                    "(1) construction type and era, " +
                    "(2) primary engineering purpose, " +
                    "(3) greatest construction challenge, " +
                    "(4) estimated ongoing maintenance complexity."),
                bridge,
                tower
            })
        };

        var response = await chatClient.GetResponseAsync(messages);
        Console.WriteLine($"Comparative Report:\n{response.Text}");
    }

    // Part 4 ── Run a multi-turn advisory conversation using AssetAdvisor
    private static async Task RunAdvisorySessionAsync(IChatClient chatClient, DataContent photo)
    {
        var advisor = new AssetAdvisor(chatClient);
        await advisor.LoadAssetAsync(photo);

        string[] questions =
        [
            "What rehabilitation strategies would you recommend for a structure of this age and type?",
            "How would prolonged exposure to salt air and high winds accelerate deterioration here?",
            "Which structural monitoring sensors would you install, and at what locations on this structure?"
        ];

        foreach (var question in questions)
        {
            Console.WriteLine($"\nEngineer:  {question}");
            var answer = await advisor.AskAsync(question);
            Console.WriteLine($"Advisor:   {answer}");
        }
    }
}

/// <summary>
/// Maintains a multi-turn conversation about a single structure photograph.
/// Demonstrates the Document Q&A pattern: load a visual document once,
/// then ask as many follow-up questions as needed while preserving context.
/// </summary>
public sealed class AssetAdvisor
{
    private readonly IChatClient _chatClient;
    private readonly List<ChatMessage> _history;
    private DataContent? _photo;

    public AssetAdvisor(IChatClient chatClient)
    {
        _chatClient = chatClient;
        _history =
        [
            new ChatMessage(ChatRole.System,
                """
                You are a senior infrastructure asset advisor with 30 years of field experience.
                When answering follow-up questions always reference specific visual details
                visible in the uploaded photograph. Keep each answer under 100 words.
                """)
        ];
    }

    /// <summary>
    /// Loads a photo and asks the model for an initial structural overview.
    /// The overview is added to conversation history so subsequent questions
    /// can refer back to it.
    /// </summary>
    public async Task LoadAssetAsync(DataContent photo)
    {
        _photo = photo;

        _history.Add(new ChatMessage(ChatRole.User, new AIContent[]
        {
            new TextContent(
                "I am uploading a field photograph of an infrastructure asset. " +
                "Please give me a one-paragraph structural overview."),
            _photo
        }));

        var response = await _chatClient.GetResponseAsync(_history);
        _history.Add(new ChatMessage(ChatRole.Assistant, response.Text));

        Console.WriteLine($"Asset loaded. Overview:\n{response.Text}");
    }

    /// <summary>
    /// Asks a follow-up question. The photo is re-attached so the model can
    /// reference specific visual details in its answer.
    /// </summary>
    public async Task<string> AskAsync(string question)
    {
        _history.Add(new ChatMessage(ChatRole.User, new AIContent[]
        {
            new TextContent(question),
            _photo!
        }));

        var response = await _chatClient.GetResponseAsync(_history);
        _history.Add(new ChatMessage(ChatRole.Assistant, response.Text));

        return response.Text;
    }
}

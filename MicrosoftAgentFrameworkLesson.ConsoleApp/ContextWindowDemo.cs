using Microsoft.ML.Tokenizers;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

public static class ContextWindowDemo
{
    // A library book catalog — completely unrelated to the official docs examples
    private static readonly Dictionary<string, string> BookCatalog = new()
    {
        ["The Midnight Garden"] = "A retired botanist discovers that her neglected rooftop garden blooms only under moonlight, attracting rare nocturnal pollinators from across the city. As she documents each species, she uncovers a forgotten Victorian seed vault hidden beneath the building's foundations.",
        ["Echoes of Iron"] = "Set in 1920s Pittsburgh, a young steelworker secretly photographs the brutal conditions inside the mills. When his images leak to the press, he becomes both a hero to the labor movement and a target for the industrialists who built the city.",
        ["The Cartographer's Daughter"] = "Born on a remote island, Lina inherits her father's passion for mapping uncharted coastlines. She sails along the jagged northern shores, cataloging every inlet and reef, only to find that the most dangerous territory lies within her own family's past.",
        ["Voltage"] = "A biomedical engineer develops a neural implant that restores movement to paralyzed patients. But when test subjects begin sharing the same vivid dream, she realizes the device is doing far more than stimulating motor neurons.",
        ["Flour & Flame"] = "After losing a Michelin-starred restaurant to a fire, a pastry chef rebuilds her career from a converted shipping container in a small harbor town. Her sourdough becomes legendary, but success threatens to pull her back into the high-pressure world she fled.",
        ["The Glass Census"] = "In a near-future city where every citizen wears a biometric bracelet, a census worker discovers that thousands of people simply do not exist in the system. Her investigation reveals a parallel community living entirely off-grid beneath the gleaming towers.",
        ["Canopy"] = "An arborist is hired to survey the oldest trees in a national forest scheduled for selective logging. Deep in the canopy, she finds carvings that predate European contact by centuries, forcing a collision between preservation science and indigenous land rights."
    };

    public static Task RunAsync()
    {
        Tokenizer tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o");

        // ══════════════════════════════════════════════════
        // PART 1 — Visualize Context Window Budget
        // ══════════════════════════════════════════════════
        Console.WriteLine("═══ Part 1: Context Window Budget ═══\n");

        const int gpt4oContextWindow = 128_000;
        string systemMessage = "You are a helpful librarian assistant. Recommend books based on the reader's interests. Only recommend books from the catalog provided below.";
        string userMessage = "I enjoy mystery novels with strong female leads and scientific themes.";

        int systemTokens = tokenizer.CountTokens(systemMessage);
        int userTokens = tokenizer.CountTokens(userMessage);
        int reservedForOutput = 1_000; // reserve tokens for the model's response

        Console.WriteLine($"Model context window     : {gpt4oContextWindow:N0} tokens");
        Console.WriteLine($"System message           : {systemTokens} tokens");
        Console.WriteLine($"User message             : {userTokens} tokens");
        Console.WriteLine($"Reserved for output      : {reservedForOutput:N0} tokens");

        int availableForCatalog = gpt4oContextWindow - systemTokens - userTokens - reservedForOutput;
        Console.WriteLine($"Available for catalog    : {availableForCatalog:N0} tokens");

        // ══════════════════════════════════════════════════
        // PART 2 — Measure Token Cost Per Book
        // ══════════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 2: Token Cost Per Book ═══\n");

        Console.WriteLine($"{"Book Title",-35} {"Summary Chars",14} {"Tokens",7}");
        Console.WriteLine(new string('─', 60));

        int totalCatalogTokens = 0;
        foreach ((string title, string summary) in BookCatalog)
        {
            string entry = $"Title: {title}\nSummary: {summary}\n";
            int entryTokens = tokenizer.CountTokens(entry);
            totalCatalogTokens += entryTokens;

            string displayTitle = title.Length > 32 ? title[..32] + "..." : title;
            Console.WriteLine($"{displayTitle,-35} {summary.Length,14} {entryTokens,7}");
        }

        Console.WriteLine(new string('─', 60));
        Console.WriteLine($"{"TOTAL",-35} {"",14} {totalCatalogTokens,7}");
        Console.WriteLine($"\nFull catalog fits in budget: {(totalCatalogTokens <= availableForCatalog ? "YES" : "NO")}");

        // ══════════════════════════════════════════════════
        // PART 3 — Simulate a Small Context Window
        // ══════════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 3: Simulating a Small Context Window (500 tokens) ═══\n");

        const int tinyContextWindow = 500;
        int tinyAvailable = tinyContextWindow - systemTokens - userTokens - reservedForOutput;
        Console.WriteLine($"Tiny context window      : {tinyContextWindow} tokens");
        Console.WriteLine($"After system + user      : {tinyAvailable} tokens available for catalog\n");

        // Greedily pack books until the budget runs out
        int usedTokens = 0;
        int booksIncluded = 0;
        List<string> includedTitles = [];
        List<string> excludedTitles = [];

        foreach ((string title, string summary) in BookCatalog)
        {
            string entry = $"Title: {title}\nSummary: {summary}\n";
            int entryTokens = tokenizer.CountTokens(entry);

            if (usedTokens + entryTokens <= tinyAvailable)
            {
                usedTokens += entryTokens;
                booksIncluded++;
                includedTitles.Add(title);
            }
            else
            {
                excludedTitles.Add(title);
            }
        }

        Console.WriteLine($"Books that fit           : {booksIncluded} / {BookCatalog.Count}");
        Console.WriteLine($"Tokens used              : {usedTokens} / {tinyAvailable}");
        Console.WriteLine($"Included                 : {string.Join(", ", includedTitles)}");
        Console.WriteLine($"Excluded (no room)       : {string.Join(", ", excludedTitles)}");

        // ══════════════════════════════════════════════════
        // PART 4 — Trimming Strategy with GetIndexByTokenCount
        // ══════════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 4: Trimming Long Text to Fit ═══\n");

        string fullCatalogText = string.Join("\n\n", BookCatalog.Select(b => $"Title: {b.Key}\nSummary: {b.Value}"));
        int fullTokens = tokenizer.CountTokens(fullCatalogText);
        Console.WriteLine($"Full catalog text tokens : {fullTokens}");

        const int trimTarget = 200;
        int trimIndex = tokenizer.GetIndexByTokenCount(fullCatalogText, trimTarget, out string? processedText, out _);
        processedText ??= fullCatalogText;
        string trimmedText = processedText[..trimIndex];
        int trimmedTokens = tokenizer.CountTokens(trimmedText);

        Console.WriteLine($"Trimmed to ~{trimTarget} tokens    : {trimmedTokens} actual tokens");
        Console.WriteLine($"Trimmed text preview     :\n");
        Console.WriteLine(trimmedText);
        Console.WriteLine("\n  [... truncated ...]");

        // ══════════════════════════════════════════════════
        // PART 5 — Context Window Comparison Across Models
        // ══════════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 5: Context Window Comparison ═══\n");

        var models = new (string Name, int ContextWindow)[]
        {
            ("GPT-3.5 Turbo", 16_385),
            ("GPT-4", 128_000),
            ("GPT-4o", 128_000),
            ("GPT-4o mini", 128_000),
            ("GPT-4.1", 1_047_576),
            ("Claude 3.5 Sonnet", 200_000)
        };

        int promptOverhead = systemTokens + userTokens + totalCatalogTokens;
        Console.WriteLine($"{"Model",-25} {"Context Window",15} {"After Prompt",15} {"Utilization",12}");
        Console.WriteLine(new string('─', 70));

        foreach ((string name, int window) in models)
        {
            int remaining = window - promptOverhead;
            double utilization = (double)promptOverhead / window * 100;
            Console.WriteLine($"{name,-25} {window,15:N0} {remaining,15:N0} {utilization,10:F2} %");
        }

        return Task.CompletedTask;
    }
}

using Microsoft.ML.Tokenizers;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

public static class TokenizationDemo
{
    // A small recipe catalog — completely unrelated to the official docs examples
    private static readonly string[] RecipeCatalog =
    [
        "Creamy mushroom risotto with parmesan cheese and fresh thyme, slow-cooked for 25 minutes until perfectly al dente.",
        "Spicy Thai basil chicken stir-fry served over jasmine rice with crispy shallots and a squeeze of lime.",
        "Classic New York cheesecake with a graham cracker crust, topped with fresh strawberry compote.",
        "Grilled salmon fillet glazed with honey-soy marinade, accompanied by roasted asparagus and quinoa.",
        "Authentic Neapolitan margherita pizza with San Marzano tomatoes, fresh mozzarella, and basil leaves."
    ];

    public static Task RunAsync()
    {
        // Initialize the Tiktoken tokenizer for the gpt-4o model
        Tokenizer tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o");

        // ══════════════════════════════════════════════
        // PART 1 — Tokenize a Single Recipe
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 1: Tokenize a Single Recipe ═══\n");

        string sampleRecipe = RecipeCatalog[0];
        Console.WriteLine($"Original text:\n  \"{sampleRecipe}\"\n");

        // Count tokens
        int tokenCount = tokenizer.CountTokens(sampleRecipe);
        Console.WriteLine($"Token count: {tokenCount}");

        // Encode to token IDs
        IReadOnlyList<int> tokenIds = tokenizer.EncodeToIds(sampleRecipe);
        Console.WriteLine($"Token IDs: [{string.Join(", ", tokenIds)}]");

        // Encode to detailed tokens (value + ID pairs)
        IReadOnlyList<EncodedToken> detailedTokens = tokenizer.EncodeToTokens(sampleRecipe, out _);
        Console.WriteLine("\nDetailed tokens:");
        foreach (EncodedToken token in detailedTokens)
        {
            Console.WriteLine($"  ID: {token.Id,6}  →  \"{token.Value}\"");
        }

        // Decode back to text
        string? decoded = tokenizer.Decode(tokenIds);
        Console.WriteLine($"\nDecoded text:\n  \"{decoded}\"");
        Console.WriteLine($"Round-trip match: {sampleRecipe == decoded}\n");

        // ══════════════════════════════════════════════
        // PART 2 — Compare Token Counts Across Recipes
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Part 2: Token Counts Across Recipes ═══\n");

        Console.WriteLine($"{"Recipe",-60} {"Chars",6} {"Tokens",7}");
        Console.WriteLine(new string('─', 75));

        foreach (string recipe in RecipeCatalog)
        {
            int count = tokenizer.CountTokens(recipe);
            string preview = recipe.Length > 57 ? recipe[..57] + "..." : recipe;
            Console.WriteLine($"{preview,-60} {recipe.Length,6} {count,7}");
        }

        // ══════════════════════════════════════════════
        // PART 3 — Context Window Management
        // ══════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 3: Context Window Management ═══\n");

        // Simulate a prompt that combines all recipes
        string fullPrompt = "You are a chef assistant. Summarize these recipes:\n\n"
                            + string.Join("\n\n", RecipeCatalog.Select((r, i) => $"{i + 1}. {r}"));

        int promptTokens = tokenizer.CountTokens(fullPrompt);
        const int modelContextWindow = 128_000; // gpt-4o context window
        int remainingTokens = modelContextWindow - promptTokens;

        Console.WriteLine($"Full prompt token count : {promptTokens}");
        Console.WriteLine($"Model context window    : {modelContextWindow:N0}");
        Console.WriteLine($"Remaining for output    : {remainingTokens:N0}");

        // Trim to first N tokens
        const int maxInputTokens = 50;
        int trimIndex = tokenizer.GetIndexByTokenCount(fullPrompt, maxInputTokens, out string? processed, out _);
        processed ??= fullPrompt;
        string trimmed = processed[..trimIndex];

        Console.WriteLine($"\nTrimmed to first {maxInputTokens} tokens:");
        Console.WriteLine($"  \"{trimmed}...\"");
        Console.WriteLine($"  Actual token count: {tokenizer.CountTokens(trimmed)}");

        // ══════════════════════════════════════════════
        // PART 4 — Token-Based Cost Estimation
        // ══════════════════════════════════════════════
        Console.WriteLine("\n═══ Part 4: Token-Based Cost Estimation ═══\n");

        // Hypothetical pricing: $2.50 per 1M input tokens, $10.00 per 1M output tokens (gpt-4o pricing)
        const decimal inputPricePerMillionTokens = 2.50m;
        const decimal outputPricePerMillionTokens = 10.00m;
        const int estimatedOutputTokens = 200;

        decimal inputCost = promptTokens / 1_000_000m * inputPricePerMillionTokens;
        decimal outputCost = estimatedOutputTokens / 1_000_000m * outputPricePerMillionTokens;
        decimal totalCost = inputCost + outputCost;

        Console.WriteLine($"Input tokens     : {promptTokens,8}  →  ${inputCost:F6}");
        Console.WriteLine($"Output tokens    : {estimatedOutputTokens,8}  →  ${outputCost:F6}");
        Console.WriteLine($"Estimated total  :           →  ${totalCost:F6}");

        return Task.CompletedTask;
    }
}

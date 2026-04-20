using Microsoft.ML.Tokenizers;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

public static class HowLlmsWorkDemo
{
    // Original domain: short astronomy / constellation descriptions.
    private static readonly string[] ConstellationTexts =
    [
        "Orion the hunter shines in the winter sky.",
        "Cassiopeia forms a distinct W shape above.",
        "Ursa Major hosts the famous Big Dipper stars."
    ];

    public static Task RunAsync()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║  How LLMs Work — Four-Stage Pipeline (Simulation)    ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝\n");

        Tokenizer tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o");
        string sample = ConstellationTexts[0];

        // ══════════════════════════════════════════════
        // STAGE 1 — Tokenization & ID Assignment
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Stage 1: Tokenization & ID Assignment ═══");
        Console.WriteLine($"Input : \"{sample}\"\n");

        IReadOnlyList<EncodedToken> tokens = tokenizer.EncodeToTokens(sample, out _);
        Console.WriteLine($"{"Token",-15} {"ID",10}");
        Console.WriteLine(new string('─', 27));
        foreach (EncodedToken t in tokens)
        {
            Console.WriteLine($"{"\"" + t.Value + "\"",-15} {t.Id,10}");
        }

        IReadOnlyList<int> ids = tokenizer.EncodeToIds(sample);
        Console.WriteLine($"\nID sequence: [{string.Join(", ", ids)}]\n");

        // ══════════════════════════════════════════════
        // STAGE 2 — Contextual Embedding (Simulated)
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Stage 2: Contextual Embedding (Simulated) ═══");
        Console.WriteLine("Each token ID is mapped to a dense vector that captures its meaning.\n");

        foreach (EncodedToken t in tokens.Take(5))
        {
            double[] emb = SimulateEmbedding(t.Id, dim: 4);
            string vec = "[" + string.Join(", ", emb.Select(x => x.ToString("F3"))) + "]";
            Console.WriteLine($"  \"{t.Value}\"  →  {vec}");
        }
        Console.WriteLine();

        // ══════════════════════════════════════════════
        // STAGE 3 — Next Token Prediction (Autoregressive Loop)
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Stage 3: Next Token Prediction (Autoregressive) ═══");
        Console.WriteLine("The model uses prior tokens to predict the most probable next token.\n");

        List<int> context = [];
        for (int i = 0; i < Math.Min(6, ids.Count); i++)
        {
            int nextId = ids[i];
            string soFar = context.Count == 0 ? "(empty)" : tokenizer.Decode(context) ?? "";
            Console.WriteLine($"  Step {i + 1}");
            Console.WriteLine($"    Context so far : \"{soFar}\"");
            Console.WriteLine($"    Predicted next : ID {nextId} (\"{tokens[i].Value}\")\n");
            context.Add(nextId);
        }

        // ══════════════════════════════════════════════
        // STAGE 4 — Training Loop (Loss + Weight Adjustment)
        // ══════════════════════════════════════════════
        Console.WriteLine("═══ Stage 4: Training Loop (Simulated Loss) ═══");
        Console.WriteLine("Predicted probabilities are compared to the ground-truth token using cross-entropy.\n");

        Dictionary<string, double> candidateProbs = new()
        {
            { "shines", 0.62 },
            { "glows",  0.21 },
            { "burns",  0.10 },
            { "orbits", 0.05 },
            { "spins",  0.02 }
        };
        const string truth = "shines";
        double pCorrect = candidateProbs[truth];
        double crossEntropyLoss = -Math.Log(pCorrect);

        Console.WriteLine($"{"Candidate",-12} {"Probability",12}");
        Console.WriteLine(new string('─', 25));
        foreach ((string word, double p) in candidateProbs)
        {
            string marker = word == truth ? "  ← truth" : "";
            Console.WriteLine($"{word,-12} {p,12:F3}{marker}");
        }

        Console.WriteLine();
        Console.WriteLine($"Cross-entropy loss = -log({pCorrect:F3}) = {crossEntropyLoss:F4}");
        Console.WriteLine("Backpropagation then adjusts the weights so P(truth) grows next time.\n");

        return Task.CompletedTask;
    }

    private static double[] SimulateEmbedding(int tokenId, int dim)
    {
        // Deterministic pseudo-random unit vector derived from the token ID.
        // NOT a real embedding — illustrative only.
        Random rng = new(tokenId);
        double[] v = new double[dim];
        double norm = 0;
        for (int i = 0; i < dim; i++)
        {
            v[i] = rng.NextDouble() * 2 - 1;
            norm += v[i] * v[i];
        }
        norm = Math.Sqrt(norm);
        for (int i = 0; i < dim; i++) v[i] /= norm;
        return v;
    }
}

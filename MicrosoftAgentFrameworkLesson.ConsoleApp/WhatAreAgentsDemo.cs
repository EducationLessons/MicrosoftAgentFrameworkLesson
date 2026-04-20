namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

// Domain: an antique-restoration workshop agent.
// Purpose: illustrate the three agent pillars — Reasoning & Decision-Making,
// Tool Usage, and Context Awareness — without calling a real LLM.
// Every "AI" step here is deterministic and hand-written so the concept is visible.
public static class WhatAreAgentsDemo
{
    public static Task RunAsync()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  What Are Agents? — Three Pillars (Workshop Simulation)  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════╝\n");

        WorkshopAgent agent = new();

        // A series of restoration requests that arrive over time.
        // The agent accumulates context across them.
        string[] objectives =
        [
            "Appraise and restore a 1890s brass pocket watch with a cracked crystal.",
            "Estimate restoration for a 1920s walnut jewelry box with a loose hinge.",
            "Revalue the same 1890s pocket watch after polishing."
        ];

        foreach (string objective in objectives)
        {
            agent.Accomplish(objective);
            Console.WriteLine(new string('═', 60));
        }

        Console.WriteLine("\nThe agent combined reasoning, tools, and context to accomplish each objective.");
        return Task.CompletedTask;
    }
}

// A deliberately small "agent" implementation whose three methods map directly
// to the three pillars in the diagram: Reason → UseTools → RememberContext.
internal sealed class WorkshopAgent
{
    // PILLAR 3 — Context Awareness: durable memory across objectives.
    private readonly List<string> _history = [];
    private readonly Dictionary<string, decimal> _appraisalCache = new(StringComparer.OrdinalIgnoreCase);

    public void Accomplish(string objective)
    {
        Console.WriteLine($"\n► Objective: {objective}\n");

        // PILLAR 1 — Reasoning & Decision-Making:
        // The agent inspects the objective and decides which tools are needed.
        Plan plan = Reason(objective);
        Console.WriteLine("  [Reasoning] Selected plan:");
        foreach (string step in plan.Steps)
        {
            Console.WriteLine($"    - {step}");
        }
        Console.WriteLine();

        // PILLAR 2 — Tool Usage:
        // Each step invokes a concrete tool (a normal C# function).
        decimal totalCost = 0;
        string itemKey = plan.ItemKey;

        if (plan.NeedsEraLookup)
        {
            string era = EraLookupTool(itemKey);
            Console.WriteLine($"  [Tool: EraLookup]      \"{itemKey}\" → {era}");
        }

        if (plan.NeedsMaterialLookup)
        {
            string material = MaterialLookupTool(itemKey);
            Console.WriteLine($"  [Tool: MaterialLookup] \"{itemKey}\" → {material}");
        }

        if (plan.NeedsPriceEstimate)
        {
            // Context-aware: reuse cached appraisal if we've seen this item before.
            if (_appraisalCache.TryGetValue(itemKey, out decimal cached))
            {
                totalCost = cached * 0.9m; // post-polish revaluation discount
                Console.WriteLine($"  [Context Hit]          prior appraisal for \"{itemKey}\" = {cached:C}");
                Console.WriteLine($"  [Tool: PriceEstimate]  revalued at {totalCost:C} (−10% post-polish)");
            }
            else
            {
                totalCost = PriceEstimateTool(itemKey);
                _appraisalCache[itemKey] = totalCost;
                Console.WriteLine($"  [Tool: PriceEstimate]  {totalCost:C}");
            }
        }

        // PILLAR 3 — Context Awareness: record what we did so future objectives benefit.
        string outcome = $"{itemKey} → {totalCost:C}";
        _history.Add(outcome);

        Console.WriteLine($"\n  [Memory] history now has {_history.Count} past job(s):");
        foreach (string h in _history)
        {
            Console.WriteLine($"    • {h}");
        }
        Console.WriteLine($"\n  ✓ Objective accomplished.");
    }

    // ----- Reasoning -----
    // In a real agent an LLM produces the plan. Here, a simple rule-based planner
    // stands in so the concept is visible without an API key.
    private static Plan Reason(string objective)
    {
        string lower = objective.ToLowerInvariant();
        string itemKey =
            lower.Contains("pocket watch") ? "1890s brass pocket watch" :
            lower.Contains("jewelry box") ? "1920s walnut jewelry box" :
            "unknown artifact";

        bool revalue = lower.Contains("revalue") || lower.Contains("after polishing");

        List<string> steps = [];
        if (!revalue) steps.Add("Identify era");
        if (!revalue) steps.Add("Identify material");
        steps.Add(revalue ? "Revalue against prior appraisal" : "Estimate restoration price");

        return new Plan(
            ItemKey: itemKey,
            Steps: steps,
            NeedsEraLookup: !revalue,
            NeedsMaterialLookup: !revalue,
            NeedsPriceEstimate: true);
    }

    // ----- Tools (PILLAR 2) -----
    // Each method is a "tool the agent can call" — just a normal function.
    private static string EraLookupTool(string item) => item switch
    {
        "1890s brass pocket watch" => "Late Victorian (1890–1901)",
        "1920s walnut jewelry box" => "Art Deco (1920–1935)",
        _ => "Unknown era"
    };

    private static string MaterialLookupTool(string item) => item switch
    {
        "1890s brass pocket watch" => "Brass case, mineral-glass crystal",
        "1920s walnut jewelry box" => "American black walnut, brass hinges",
        _ => "Unknown material"
    };

    private static decimal PriceEstimateTool(string item) => item switch
    {
        "1890s brass pocket watch" => 240.00m,
        "1920s walnut jewelry box" => 180.00m,
        _ => 0m
    };

    private sealed record Plan(
        string ItemKey,
        List<string> Steps,
        bool NeedsEraLookup,
        bool NeedsMaterialLookup,
        bool NeedsPriceEstimate);
}

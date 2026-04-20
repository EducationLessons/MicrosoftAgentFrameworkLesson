namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

// Domain: a restaurant launching a new menu item.
// Purpose: illustrate what a workflow is — a sequence of steps that take an idea
// to a goal — and the four observations from the diagram:
//   1. Subtasks      — each step contains smaller steps
//   2. Specialization — different specialists own different phases
//   3. Non-linear    — testing can send you back to implementation
//   4. Coordination  — planning and communication tie it together
// The demo also contrasts a SIMPLE workflow (daily soup) against a COMPLEX one
// (new signature dish), and finally hints at how an AI agent would supercharge
// a single phase — turning the workflow into an agentic workflow.
public static class WhatAreWorkflowsDemo
{
    public static Task RunAsync()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  What Are Workflows? — Restaurant Menu Launch Simulation ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════╝\n");

        // ── 1. SIMPLE workflow: idea → production in a few steps ──
        Console.WriteLine(">> SIMPLE workflow: today's daily soup\n");
        SimpleWorkflow daily = new("Tomato-basil bisque");
        daily.Run();

        Console.WriteLine(new string('═', 60) + "\n");

        // ── 2. COMPLEX workflow: a five-phase initiative with specialists,
        //    subtasks, and a non-linear loop when QA fails. ──
        Console.WriteLine(">> COMPLEX workflow: launching a new signature dish\n");
        ComplexWorkflow launch = new("Smoked-paprika lamb tagine");
        launch.Run();

        Console.WriteLine(new string('═', 60) + "\n");

        // ── 3. AGENTIC workflow: same complex pipeline, but one phase is
        //    handed to an "agent" that reasons about which subtask to do. ──
        Console.WriteLine(">> AGENTIC workflow: an agent drives the Design phase\n");
        AgenticWorkflow agentic = new("Charred-citrus sea bass");
        agentic.Run();

        Console.WriteLine("\nWorkflows turn an idea into a goal. Agents inside them turn rigid steps into adaptive ones.");
        return Task.CompletedTask;
    }
}

// ── SIMPLE: minimal sequence, no branching, no specialists. ──
internal sealed class SimpleWorkflow
{
    private readonly string _idea;
    public SimpleWorkflow(string idea) => _idea = idea;

    public void Run()
    {
        Console.WriteLine($"  Idea     : {_idea}");
        Console.WriteLine("  Step 1   : Pull ingredients from pantry");
        Console.WriteLine("  Step 2   : Cook on stove for 25 minutes");
        Console.WriteLine("  Step 3   : Serve to dining room");
        Console.WriteLine($"  Goal     : {_idea} on the menu (≈ 30 minutes)");
    }
}

// ── COMPLEX: five phases, each with subtasks, owned by different specialists,
//    with a non-linear retry when QA finds a defect. ──
internal sealed class ComplexWorkflow
{
    private readonly string _dishName;
    private int _qaAttempts;

    public ComplexWorkflow(string dishName) => _dishName = dishName;

    public void Run()
    {
        Console.WriteLine($"  Idea: {_dishName}\n");

        RunPhase("1. Requirements", "Product Manager", new[]
        {
            "Survey regulars about flavour preferences",
            "Pick a $24–$32 price band",
            "Confirm dietary tags (gluten-free, halal)"
        });

        RunPhase("2. Design & Architecture", "Head Chef", new[]
        {
            "Sketch the plating",
            "Pick proteins, spices, and side starches",
            "Source two backup suppliers per ingredient"
        });

        RunPhase("3. Implementation", "Sous Chef", new[]
        {
            "Cook three test batches",
            "Time each batch to ≤ 12 minutes service-window",
            "Document the final recipe card"
        });

        // PHASE 4 demonstrates Non-Linear Progress:
        // QA fails the first time, which forces a loop back to Implementation.
        bool qaPassed = false;
        while (!qaPassed)
        {
            _qaAttempts++;
            Console.WriteLine($"  ─── 4. Testing (QA, attempt #{_qaAttempts}) ────────────────");
            Console.WriteLine("       Owner: QA Lead");
            Console.WriteLine("       • Blind taste panel of 6 regulars");
            Console.WriteLine("       • Cross-check allergen labels");
            Console.WriteLine("       • Verify food-safety temperatures");

            if (_qaAttempts == 1)
            {
                Console.WriteLine("       ✗ DEFECT: panel reports the sauce is too salty.");
                Console.WriteLine("       ↩  Loop back to phase 3 (Implementation)\n");

                // Non-linear loop: re-run a slimmer Implementation pass.
                RunPhase("3'. Implementation (rework)", "Sous Chef", new[]
                {
                    "Reduce salt by 20% in the reduction",
                    "Re-run one test batch"
                });
            }
            else
            {
                Console.WriteLine("       ✓ All checks pass.\n");
                qaPassed = true;
            }
        }

        RunPhase("5. Deployment", "Floor Manager", new[]
        {
            "Print menu inserts and update POS",
            "Brief servers on allergens and pairings",
            "Schedule launch-night service"
        });

        Console.WriteLine($"  Goal: \"{_dishName}\" launched after {_qaAttempts} QA cycle(s) " +
                          "across 5 specialists — coordination held it together.");
    }

    // Each phase prints owner + subtasks, satisfying the "Subtasks",
    // "Specialization", and "Coordination" observations from the diagram.
    private static void RunPhase(string phaseName, string owner, string[] subtasks)
    {
        Console.WriteLine($"  ─── {phaseName} ──────────────────────────────");
        Console.WriteLine($"       Owner: {owner}");
        foreach (string t in subtasks)
        {
            Console.WriteLine($"       • {t}");
        }
        Console.WriteLine("       ✓ Phase complete.\n");
    }
}

// ── AGENTIC: same shape as a workflow phase, but one step is handed to a
// tiny "agent" that picks a subtask based on the input. The agent has no LLM
// here — it is rule-based — so the structural idea is what matters: a phase
// becomes adaptive when a reasoning component decides what to do inside it. ──
internal sealed class AgenticWorkflow
{
    private readonly string _dishName;
    public AgenticWorkflow(string dishName) => _dishName = dishName;

    public void Run()
    {
        Console.WriteLine($"  Idea: {_dishName}\n");

        Console.WriteLine("  ─── 1. Requirements (human) ──────────────────");
        Console.WriteLine("       • Brief: 'a light, citrus-forward summer entrée'\n");

        // The Design phase is the agentic part.
        DesignBrief brief = new(
            DishName: _dishName,
            Style: "light",
            Season: "summer",
            FlavourCue: "citrus");

        Console.WriteLine("  ─── 2. Design (agent-driven) ─────────────────");
        Console.WriteLine("       Owner: ChefAgent (reasoning + tools + context)\n");

        ChefAgent agent = new();
        agent.DesignDish(brief);

        Console.WriteLine("\n  ─── 3..5 (handled by the rest of the workflow) ─");
        Console.WriteLine("       Implementation, Testing, Deployment proceed as before.\n");

        Console.WriteLine($"  Goal: \"{_dishName}\" designed by an agent, then executed by humans.");
    }
}

// A trivial stand-in for an LLM-powered agent: it inspects the brief and picks
// a plating, a protein, and a sauce. In a real Microsoft Agent Framework demo
// this would be an AIAgent built from a ChatClient with tools; here it is a
// switch expression so the lesson stays focused on the workflow concept.
internal sealed class ChefAgent
{
    public void DesignDish(DesignBrief brief)
    {
        Console.WriteLine($"       [Reason] Brief is {brief.Style}/{brief.Season}/{brief.FlavourCue}");

        string protein = PickProtein(brief);
        string sauce = PickSauce(brief);
        string plating = PickPlating(brief);

        Console.WriteLine($"       [Tool: ProteinPicker] → {protein}");
        Console.WriteLine($"       [Tool: SaucePicker]   → {sauce}");
        Console.WriteLine($"       [Tool: PlatingPicker] → {plating}");
        Console.WriteLine($"       [Decision] Final design for \"{brief.DishName}\":");
        Console.WriteLine($"                  {protein} with {sauce}, plated {plating}.");
    }

    private static string PickProtein(DesignBrief b) => b.Style switch
    {
        "light" => "wild sea bass fillet",
        "rich"  => "braised short rib",
        _        => "roast chicken thigh"
    };

    private static string PickSauce(DesignBrief b) => b.FlavourCue switch
    {
        "citrus" => "charred-lemon beurre blanc",
        "smoke"  => "smoked-paprika jus",
        _         => "herb butter"
    };

    private static string PickPlating(DesignBrief b) => b.Season switch
    {
        "summer" => "on a chilled stone slab with shaved fennel",
        "winter" => "on a warmed bowl with root-vegetable purée",
        _         => "on a flat white plate with seasonal greens"
    };
}

internal sealed record DesignBrief(
    string DishName,
    string Style,
    string Season,
    string FlavourCue);

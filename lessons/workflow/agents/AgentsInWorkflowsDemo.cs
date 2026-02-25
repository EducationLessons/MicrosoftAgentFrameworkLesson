// AgentsInWorkflowsDemo.cs
// Demonstrates Microsoft Agent Framework — Agents in Workflows:
// 1. Creating ChatClientAgent from IChatClient (OpenAI)
// 2. Using agents directly as executors in WorkflowBuilder
// 3. TurnToken pattern — agents cache messages, process only on TurnToken
// 4. Streaming agent responses with AgentResponseUpdateEvent
// 5. Fan-out: sending one agent's output to multiple agents in parallel
//
// Scenario: Recipe Creation Pipeline
// 1. Chef Agent receives ingredients and creates a recipe.
// 2. Nutritionist Agent analyzes the recipe nutritionally.
// 3. Presenter Agent creates a final appetizing summary.
// Fan-out demo: Chef output goes to both Nutritionist and Critic in parallel.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

public static class AgentsInWorkflowsDemo
{
    public static async Task RunAsync()
    {
        // ── OpenAI Setup ─────────────────────────────────────────

        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
      

        IChatClient chatClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        Console.WriteLine("====== Agents in Workflows — Recipe Pipeline ======\n");

        await Demo1_LinearPipelineAsync(chatClient);
        await Demo2_FanOutPipelineAsync(chatClient);
    }

    // ══════════════════════════════════════════════════════════
    // Demo 1 — Linear Agent Pipeline (Streaming)
    // Chef → Nutritionist → Presenter
    // ══════════════════════════════════════════════════════════
    private static async Task Demo1_LinearPipelineAsync(IChatClient chatClient)
    {
        Console.WriteLine("=== Demo 1: Linear Agent Pipeline ===");
        Console.WriteLine("Input: chicken, garlic, lemon, rosemary\n");

        // Create agents — each wraps the same IChatClient with different instructions
        var chefAgent = chatClient.AsAIAgent(
            name: "Chef",
            instructions: "You are a professional chef. "
                + "Given a list of ingredients, create a very short recipe (2-3 sentences). "
                + "Only output the recipe text, nothing else.");

        var nutritionistAgent = chatClient.AsAIAgent(
            name: "Nutritionist",
            instructions: "You are a nutritionist. "
                + "Given a recipe, provide a brief nutritional summary: approximate calories "
                + "per serving and two key nutrients. Keep it to 2 sentences maximum.");

        var presenterAgent = chatClient.AsAIAgent(
            name: "Presenter",
            instructions: "You create appetizing food summaries. "
                + "Combine the recipe and nutritional info into one short, appealing paragraph "
                + "(2-3 sentences). Only output the summary.");

        // Build a sequential workflow: Chef → Nutritionist → Presenter
        var workflow = new WorkflowBuilder(chefAgent)
            .AddEdge(chefAgent, nutritionistAgent)
            .AddEdge(nutritionistAgent, presenterAgent)
            .Build();

        // Stream execution
        await using var run = await InProcessExecution.RunStreamingAsync(
            workflow,
            new ChatMessage(ChatRole.User, "chicken, garlic, lemon, rosemary"));

        // Agents cache incoming messages — TurnToken triggers actual LLM processing
        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

        string currentAgent = "";
        await foreach (var evt in run.WatchStreamAsync())
        {
            if (evt is AgentResponseUpdateEvent update)
            {
                if (update.ExecutorId != currentAgent)
                {
                    if (currentAgent != "") Console.WriteLine("\n");
                    currentAgent = update.ExecutorId;
                    Console.Write($"[{currentAgent}] ");
                }
                Console.Write(update.Data);
            }
        }
        Console.WriteLine("\n");
    }

    // ══════════════════════════════════════════════════════════
    // Demo 2 — Fan-Out Agent Pipeline (Streaming)
    // Chef → Nutritionist  (parallel — same superstep)
    //       → Critic
    // ══════════════════════════════════════════════════════════
    private static async Task Demo2_FanOutPipelineAsync(IChatClient chatClient)
    {
        Console.WriteLine("=== Demo 2: Fan-Out Agent Pipeline ===");
        Console.WriteLine("Input: salmon, avocado, rice, soy sauce\n");

        // Fresh agents for the new workflow (workflows own their executors)
        var chefAgent = chatClient.AsAIAgent(
            name: "Chef",
            instructions: "You are a chef. Given ingredients, create a short recipe (2-3 sentences).");

        var nutritionistAgent = chatClient.AsAIAgent(
            name: "Nutritionist",
            instructions: "Briefly analyze this recipe's nutritional value (1-2 sentences).");

        var criticAgent = chatClient.AsAIAgent(
            name: "Critic",
            instructions: "As a food critic, give a brief rating and opinion (1-2 sentences).");

        // Fan-out: Chef output is sent to both Nutritionist and Critic
        var workflow = new WorkflowBuilder(chefAgent)
            .AddEdge(chefAgent, nutritionistAgent)
            .AddEdge(chefAgent, criticAgent)
            .Build();

        await using var run = await InProcessExecution.RunStreamingAsync(
            workflow,
            new ChatMessage(ChatRole.User, "salmon, avocado, rice, soy sauce"));

        await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

        string currentAgent = "";
        await foreach (var evt in run.WatchStreamAsync())
        {
            if (evt is AgentResponseUpdateEvent update)
            {
                if (update.ExecutorId != currentAgent)
                {
                    if (currentAgent != "") Console.WriteLine("\n");
                    currentAgent = update.ExecutorId;
                    Console.Write($"[{currentAgent}] ");
                }
                Console.Write(update.Data);
            }
        }
        Console.WriteLine("\n");
    }
}

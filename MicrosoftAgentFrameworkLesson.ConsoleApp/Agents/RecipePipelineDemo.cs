using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

/// <summary>
/// Demonstrates Agents in Workflows — Recipe Creation Pipeline.
/// Uses OpenAI ChatClientAgent instances directly as workflow executors.
/// </summary>
public static class RecipePipelineDemo
{
    public static async Task RunAsync()
    {
        // ── OpenAI Setup ─────────────────────────────────────
        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPENAI_API_KEY environment variable before running.");

        IChatClient chatClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        Console.WriteLine("====== Agents in Workflows — Recipe Pipeline ======\n");

        await Demo1_LinearPipelineAsync(chatClient);
        await Demo2_FanOutPipelineAsync(chatClient);
    }

    // ──────────────────────────────────────────────────────────
    // Demo 1 — Linear Agent Pipeline (Streaming)
    // Chef → Nutritionist → Presenter
    // ──────────────────────────────────────────────────────────
    private static async Task Demo1_LinearPipelineAsync(IChatClient chatClient)
    {
        Console.WriteLine("--- Demo 1: Linear Agent Pipeline (Streaming) ---");
        Console.WriteLine("Input: chicken, garlic, lemon, rosemary\n");

        var chef = chatClient.AsAIAgent(
            name: "Chef",
            instructions: "You are a professional chef. "
                + "Given a list of ingredients, create a very short recipe (2-3 sentences). "
                + "Only output the recipe text.");

        var nutritionist = chatClient.AsAIAgent(
            name: "Nutritionist",
            instructions: "You are a nutritionist. "
                + "Given a recipe, provide a brief nutritional summary: approximate calories "
                + "per serving and two key nutrients. Keep it to 2 sentences.");

        var presenter = chatClient.AsAIAgent(
            name: "Presenter",
            instructions: "You create appetizing food summaries. "
                + "Combine the recipe and nutritional info into one short, appealing paragraph "
                + "(2-3 sentences). Only output the final summary.");

        // Build a sequential workflow: Chef → Nutritionist → Presenter
        var workflow = new WorkflowBuilder(chef)
            .AddEdge(chef, nutritionist)
            .AddEdge(nutritionist, presenter)
            .Build();

        // Stream execution — agents emit AgentResponseUpdateEvent for each token
        await using var run = await InProcessExecution.RunStreamingAsync(
            workflow,
            new ChatMessage(ChatRole.User, "chicken, garlic, lemon, rosemary"));

        // TurnToken triggers actual LLM processing (agents cache messages until this)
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

    // ──────────────────────────────────────────────────────────
    // Demo 2 — Fan-Out Agent Pipeline (Streaming)
    // Chef → Nutritionist   (parallel — same superstep)
    //       → Critic
    // ──────────────────────────────────────────────────────────
    private static async Task Demo2_FanOutPipelineAsync(IChatClient chatClient)
    {
        Console.WriteLine("--- Demo 2: Fan-Out Agent Pipeline (Streaming) ---");
        Console.WriteLine("Input: salmon, avocado, rice, soy sauce\n");

        var chef = chatClient.AsAIAgent(
            name: "Chef",
            instructions: "You are a chef. Given ingredients, create a short recipe "
                + "(2-3 sentences). Only output the recipe.");

        var nutritionist = chatClient.AsAIAgent(
            name: "Nutritionist",
            instructions: "Briefly analyze this recipe's nutritional value (1-2 sentences).");

        var critic = chatClient.AsAIAgent(
            name: "Critic",
            instructions: "As a food critic, give a brief rating and opinion (1-2 sentences).");

        // Fan-out: Chef output goes to both Nutritionist and Critic in parallel
        var workflow = new WorkflowBuilder(chef)
            .AddEdge(chef, nutritionist)
            .AddEdge(chef, critic)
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

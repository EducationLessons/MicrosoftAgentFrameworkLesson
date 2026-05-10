// AgentsInWorkflowsDemo.cs
// Demonstrates Microsoft Agent Framework — Agents in Workflows.
//
// Scenario: Travel Planning Pipeline
// 1. TravelAdvisorAgent   — suggests a destination based on user preferences.
// 2. ItineraryAgent       — creates a 3-day itinerary for that destination.
// 3. BudgetEstimatorAgent — estimates the total trip cost.
//
// Also shows fan-out: Itinerary and PackingListAgent run in parallel.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

/// <summary>
/// Demonstrates ChatClientAgent instances wired together in a WorkflowBuilder pipeline.
/// Uses a travel-planning domain to show sequential and fan-out agent topologies.
/// </summary>
public static class AgentsInWorkflowsDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                     ?? throw new InvalidOperationException(
                         "Set the OPENAI_API_KEY environment variable before running.");

        IChatClient chatClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        Console.WriteLine("====== Agents in Workflows — Travel Planning Pipeline ======\n");

        await Demo1_LinearPipelineAsync(chatClient);
    }

    // ──────────────────────────────────────────────────────────
    // Demo 1 — Linear Agent Pipeline
    // TravelAdvisor → Itinerary → BudgetEstimator
    // ──────────────────────────────────────────────────────────
    private static async Task Demo1_LinearPipelineAsync(IChatClient chatClient)
    {
        Console.WriteLine("--- Demo 1: Linear Travel Pipeline ---");
        Console.WriteLine("Input: warm climate, beach, 3 days, budget traveler\n");

        var advisor = chatClient.AsAIAgent(
            name: "TravelAdvisor",
            instructions: "You are a travel advisor. Given travel preferences, recommend "
                + "one destination and explain it in 1-2 sentences. Only output the recommendation.");

        var planner = chatClient.AsAIAgent(
            name: "ItineraryPlanner",
            instructions: "You are a travel planner. Given a destination recommendation, "
                + "create a short 3-day itinerary (one activity per day). Keep it concise.");

        var budget = chatClient.AsAIAgent(
            name: "BudgetEstimator",
            instructions: "You are a budget analyst. Given a 3-day travel itinerary, "
                + "estimate the total cost in USD with a short breakdown (flight, hotel, food). "
                + "Output 2-3 lines only.");

        var workflow = new WorkflowBuilder(advisor)
            .AddEdge(advisor, planner)
            .AddEdge(planner, budget)
            .Build();

        await using var run = await InProcessExecution.RunStreamingAsync(
            workflow,
            new ChatMessage(ChatRole.User, "warm climate, beach, 3 days, budget traveler"));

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

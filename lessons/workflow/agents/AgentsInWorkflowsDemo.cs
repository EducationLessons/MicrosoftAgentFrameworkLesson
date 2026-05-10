// AgentsInWorkflowsDemo.cs
// Demonstrates Microsoft Agent Framework — Agents in Workflows.
//
// Scenario: Travel Planning Pipeline
// 1. TravelAdvisorAgent   — suggests a destination based on user preferences.
// 2. ItineraryAgent       — creates a 3-day itinerary for that destination.
// 3. BudgetEstimatorAgent — estimates the total trip cost.
//
// Demo 1: In-process streaming execution.
// Demo 2: Durable execution via Microsoft.Agents.AI.DurableTask + DTS.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DurableTask;
using Microsoft.Agents.AI.DurableTask.Workflows;
using Microsoft.Agents.AI.Workflows;
using Microsoft.DurableTask.Client.AzureManaged;
using Microsoft.DurableTask.Worker.AzureManaged;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

/// <summary>Travel preferences submitted to the durable workflow.</summary>
public record TravelRequest(string Preferences);

/// <summary>
/// Demonstrates ChatClientAgent instances wired together in a WorkflowBuilder pipeline.
/// Uses a travel-planning domain to show sequential agent topologies,
/// both in-process (Demo 1) and durable (Demo 2).
/// </summary>
public static class AgentsInWorkflowsDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                     ?? throw new InvalidOperationException(
                         "Set the OPEN_AI_KEY environment variable before running.");

        IChatClient chatClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        Console.WriteLine("====== Agents in Workflows — Travel Planning Pipeline ======\n");

        // await Demo1_LinearPipelineAsync(chatClient);
        await Demo2_DurablePipelineAsync(chatClient);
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

    // ──────────────────────────────────────────────────────────
    // Demo 2 — Durable Travel Pipeline
    // Same graph hosted via Microsoft.Agents.AI.DurableTask.
    // Requires a running Durable Task Scheduler (DTS) reachable
    // at DURABLE_TASK_SCHEDULER_CONNECTION_STRING (or localhost:8080).
    // ──────────────────────────────────────────────────────────
    private static async Task Demo2_DurablePipelineAsync(IChatClient chatClient)
    {
        Console.WriteLine("--- Demo 2: Durable Travel Pipeline ---");

        string dtsConnectionString =
            Environment.GetEnvironmentVariable("DURABLE_TASK_SCHEDULER_CONNECTION_STRING")
            ?? "Endpoint=http://localhost:8080;TaskHub=default;Authentication=None";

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

        Workflow travelPipeline = new WorkflowBuilder(advisor)
            .WithName("TravelPlanning")
            .WithDescription("Plan a trip: recommend destination, build itinerary, estimate budget")
            .AddEdge(advisor, planner)
            .AddEdge(planner, budget)
            .Build();

        IHost host = Host.CreateDefaultBuilder(Array.Empty<string>())
            .ConfigureServices(services =>
            {
                services.ConfigureDurableWorkflows(
                    workflowOptions => workflowOptions.AddWorkflow(travelPipeline),
                    workerBuilder: builder => builder.UseDurableTaskScheduler(dtsConnectionString),
                    clientBuilder: builder => builder.UseDurableTaskScheduler(dtsConnectionString));
            })
            .Build();

        await host.StartAsync();
        try
        {
            IWorkflowClient workflowClient =
                host.Services.GetRequiredService<IWorkflowClient>();

            TravelRequest request = new("warm climate, beach, 3 days, budget traveler");
            Console.WriteLine($"Starting durable workflow for: '{request.Preferences}'...\n");

            IAwaitableWorkflowRun run =
                (IAwaitableWorkflowRun)await workflowClient.RunAsync(travelPipeline, request);

            Console.WriteLine($"Workflow run id: {run.RunId}");

            string? result = await run.WaitForCompletionAsync<string>();
            Console.WriteLine($"\nWorkflow completed:\n{result}");
        }
        finally
        {
            await host.StopAsync();
        }

        Console.WriteLine("\n");
    }
}

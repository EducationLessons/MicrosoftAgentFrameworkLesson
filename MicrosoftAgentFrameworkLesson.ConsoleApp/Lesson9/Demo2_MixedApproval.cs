using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9;

/// <summary>
/// DEMO 2 — Mixed Tools: Some Require Approval, Some Do Not
///
/// Demonstrates a realistic scenario where:
///   • GetCurrentDateTime runs immediately (no approval needed)
///   • DeleteRecord requires explicit human approval before executing
///
/// This shows the recommended pattern for production agents:
///   - Read-only / low-risk tools → run freely
///   - Write / destructive tools   → wrapped in ApprovalRequiredAIFunction
///
/// The approval loop is extracted into a helper (ProcessApprovals) showing
/// how to handle the pattern correctly across multiple turns.
/// </summary>
public static class Demo2_MixedApproval
{
    // ── Tool 1: No approval required ─────────────────────────────────────────
    [Description("Get the current local date and time.")]
    static string GetCurrentDateTime()
        => $"The current date and time is {DateTime.Now:f}.";

    // ── Tool 2: Approval required (simulates a destructive action) ────────────
    [Description("Delete a record from the database by its ID.")]
    static string DeleteRecord(
        [Description("The unique ID of the record to delete.")] int recordId)
        => $"Record #{recordId} has been permanently deleted.";

    public static async Task RunAsync()
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 2 — Mixed Tools (Approve + Reject)      ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

        // GetCurrentDateTime runs freely.
        // DeleteRecord is wrapped → requires human approval before execution.
        AIFunction[] tools =
        [
            AIFunctionFactory.Create(GetCurrentDateTime),
            new ApprovalRequiredAIFunction(AIFunctionFactory.Create(DeleteRecord)),
        ];

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant. Use available tools when needed.",
                tools: tools);

        AgentSession session = await agent.CreateSessionAsync();

        // ── Turn 1: safe tool — no approval needed ────────────────────────────
        Console.WriteLine("--- Turn 1: safe tool ---");
        await RunWithApprovalLoopAsync(agent, session,
            "What time is it right now?");

        Console.WriteLine();

        // ── Turn 2: destructive tool — approval needed ────────────────────────
        Console.WriteLine("--- Turn 2: destructive tool (try rejecting!) ---");
        await RunWithApprovalLoopAsync(agent, session,
            "Please delete the record with ID 42.");

        Console.WriteLine("\n✓ Demo 2 completed.");
    }

    // ── Approval loop helper ─────────────────────────────────────────────────
    // Runs the agent and, if the response contains approval requests, asks the
    // user for each one and re-runs the agent until no more requests remain.
    static async Task RunWithApprovalLoopAsync(
        AIAgent agent, AgentSession session, string prompt)
    {
        Console.WriteLine($"Prompt  : {prompt}");

        AgentResponse response = await agent.RunAsync(prompt, session);

        // Iterate until the agent returns a final text response with no pending approvals.
        while (true)
        {
            var approvalRequests = response.Messages
                .SelectMany(m => m.Contents)
                .OfType<ToolApprovalRequestContent>()
                .ToList();

            if (approvalRequests.Count == 0)
            {
                // No more pending approvals — agent has a final answer.
                Console.WriteLine($"Response: {response.Text}");
                break;
            }

            Console.WriteLine($"\n  Agent requires approval for {approvalRequests.Count} tool call(s):");

            var approvalContents = new List<AIContent>();

            foreach (var req in approvalRequests)
            {
                var functionCall = (FunctionCallContent)req.ToolCall;
                var arguments = functionCall.Arguments is { Count: > 0 }
                    ? string.Join(", ", functionCall.Arguments.Select(kv => $"{kv.Key}: {kv.Value}"))
                    : "(none)";
                Console.WriteLine($"    Tool      : {functionCall.Name}");
                Console.WriteLine($"    Arguments : {arguments}");
                Console.Write("    Approve? (y/n): ");
                bool approved = Console.ReadLine()?.Trim().ToLower() == "y";
                approvalContents.Add(req.CreateResponse(approved));
                Console.WriteLine(approved ? "    → Approved" : "    → Rejected");
            }

            Console.WriteLine();

            // Feed all approval/rejection responses back to the agent in one message.
            var approvalMessage = new ChatMessage(ChatRole.User, approvalContents);
            response = await agent.RunAsync(approvalMessage, session);
        }
    }
}

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9;

/// <summary>
/// DEMO 1 — Function Tool with Human-in-the-Loop Approval (Approve path)
///
/// Shows the full approval flow:
///   1. Agent run → response contains FunctionApprovalRequestContent
///   2. Caller inspects the request and shows details to the user
///   3. User approves → CreateResponse(true) is passed back to the agent
///   4. Agent completes the tool call and returns the final reply
///
/// Key types:
///   • ApprovalRequiredAIFunction  — wraps an AIFunction to require approval
///   • ToolApprovalRequestContent — present in response when approval is needed
///   • ToolApprovalRequestContent.CreateResponse(bool) — builds the answer message
/// </summary>
public static class Demo1_ToolApproval
{
    // ── Function Tool ────────────────────────────────────────────────────────
    [Description("Get the current weather for a given location.")]
    static string GetWeather(
        [Description("The city or location to get the weather for.")] string location)
        => $"The weather in {location} is cloudy with a high of 15°C.";

    public static async Task RunAsync()
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 1 — Tool Approval (Approve path)        ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

        // Wrap the AIFunction in ApprovalRequiredAIFunction so that the agent
        // does NOT execute it automatically. Instead it pauses and asks the caller.
        AIFunction weatherTool = AIFunctionFactory.Create(GetWeather);
        AIFunction approvalRequiredWeatherTool = new ApprovalRequiredAIFunction(weatherTool);

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant. Use available tools when needed.",
                tools: [approvalRequiredWeatherTool]);

        // A session is required so the approval round-trip shares conversation history.
        AgentSession session = await agent.CreateSessionAsync();

        const string prompt = "What is the weather like in Amsterdam?";
        Console.WriteLine($"Prompt  : {prompt}\n");

        // ── Round 1 ──────────────────────────────────────────────────────────
        // The agent recognises it must call GetWeather but cannot execute it yet.
        // The response will contain FunctionApprovalRequestContent instead of text.
        AgentResponse response = await agent.RunAsync(prompt, session);

        // Extract all pending approval requests from the response messages.
        var approvalRequests = response.Messages
            .SelectMany(m => m.Contents)
            .OfType<ToolApprovalRequestContent>()
            .ToList();

        if (approvalRequests.Count == 0)
        {
            // No approval requested — agent answered directly (should not happen here).
            Console.WriteLine($"Response: {response.Text}");
            return;
        }

        // ── Show pending requests to the user ─────────────────────────────────
        Console.WriteLine($"Agent requires approval for {approvalRequests.Count} tool call(s):\n");
        foreach (var req in approvalRequests)
        {
            var functionCall = (FunctionCallContent)req.ToolCall;
            var arguments = functionCall.Arguments is { Count: > 0 }
                ? string.Join(", ", functionCall.Arguments.Select(kv => $"{kv.Key}: {kv.Value}"))
                : "(none)";
            Console.WriteLine($"  Tool      : {functionCall.Name}");
            Console.WriteLine($"  Arguments : {arguments}");
        }

        Console.Write("\nApprove? (y/n): ");
        bool approved = Console.ReadLine()?.Trim().ToLower() == "y";

        // ── Round 2 ──────────────────────────────────────────────────────────
        // Build one ChatMessage that bundles all approval/rejection responses.
        // Pass the same session so the agent has full conversation context.
        var approvalContents = approvalRequests
            .Select(req => req.CreateResponse(approved))
            .ToArray<AIContent>();

        var approvalMessage = new ChatMessage(ChatRole.User, approvalContents);
        AgentResponse finalResponse = await agent.RunAsync(approvalMessage, session);

        Console.WriteLine(approved
            ? $"\nApproved — Response: {finalResponse.Text}"
            : $"\nRejected — Response: {finalResponse.Text}");

        Console.WriteLine("\n✓ Demo 1 completed.");
    }
}

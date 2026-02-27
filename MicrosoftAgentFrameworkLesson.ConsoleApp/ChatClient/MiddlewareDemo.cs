using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.ChatClient;

/// <summary>
/// Custom middleware built on DelegatingChatClient.
/// Logs every request and response, and counts total tokens used.
/// </summary>
public sealed class AuditLoggingChatClient(IChatClient inner) : DelegatingChatClient(inner)
{
    private int _callNumber;

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        int id = Interlocked.Increment(ref _callNumber);
        string userText = messages.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? "(none)";

        Console.WriteLine($"  [LOG #{id}] ► {userText}");

        ChatResponse response = await base.GetResponseAsync(messages, options, cancellationToken);

        string preview = response.Text.Length > 70
            ? response.Text[..70] + "..."
            : response.Text;

        Console.WriteLine($"  [LOG #{id}] ◄ {preview}");
        Console.WriteLine($"  [LOG #{id}]   Tokens used: {response.Usage?.TotalTokenCount ?? 0}");
        return response;
    }
}

/// <summary>
/// Demonstrates DelegatingChatClient custom middleware.
/// Scenario: Customer questions answered with audit trail.
/// </summary>
public static class MiddlewareDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("Set OPEN_AI_KEY environment variable.");

        IChatClient rawClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        // Wrap with custom audit-logging middleware
        IChatClient client = new AuditLoggingChatClient(rawClient);

        Console.WriteLine("====== IChatClient — Custom Middleware (DelegatingChatClient) ======\n");

        string[] questions =
        [
            "What is cloud computing?",
            "Name two major cloud providers.",
            "What is serverless architecture in one sentence?"
        ];

        foreach (var q in questions)
        {
            await client.GetResponseAsync(q);
            Console.WriteLine();
        }
    }
}

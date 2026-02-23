using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4;

/// <summary>
/// Demo: Chat-Level Middleware
///
/// IChatClient middleware intercepts every raw call that goes from the agent
/// to the underlying LLM service (IChatClient). This is the lowest interception
/// point - below sessions, history, and function calling logic.
///
/// Common uses: detailed prompt logging, prompt modification before the request
/// reaches the AI service, response transformation, cost tracking.
///
/// Registration: build the middleware-wrapped IChatClient first with
/// chatClient.AsBuilder().Use(...).Build(), then pass it to AsAIAgent().
/// </summary>
public static class Demo1_ChatMiddleware
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo: Chat-Level Middleware ===");
        Console.WriteLine();

        // Step 1: Build the IChatClient and wrap it with middleware FIRST.
        // The chatClient.AsBuilder().Use(...).Build() pattern wraps the raw
        // IChatClient before handing it to the agent.
        IChatClient rawChatClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        IChatClient middlewareClient = rawChatClient
            .AsBuilder()
                .Use(getResponseFunc: LoggingChatMiddleware,
                     getStreamingResponseFunc: null)
            .Build();

        // Step 2: Create the agent using the middleware-wrapped IChatClient.
        AIAgent agent = middlewareClient
            .AsAIAgent(
                instructions: "You are a helpful assistant.",
                name: "Assistant");

        Console.WriteLine("User: Hello, how are you?");
        Console.WriteLine();

        AgentResponse response = await agent.RunAsync("Hello, how are you?");

        Console.WriteLine();
        Console.WriteLine($"Agent: {response.Text}");
        Console.WriteLine();
    }

    // -------------------------------------------------------------------------
    // IChatClient middleware: logs every request and response that passes
    // between the agent and the LLM service.
    // -------------------------------------------------------------------------
    static async Task<ChatResponse> LoggingChatMiddleware(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options,
        IChatClient innerChatClient,
        CancellationToken cancellationToken)
    {
        // --- Before the LLM call ---
        Console.WriteLine($"  [ChatLog] Sending {messages.Count()} message(s) to model...");
        foreach (ChatMessage msg in messages)
        {
            string preview = msg.Text?.Substring(0,
                Math.Min(msg.Text.Length, 80)) ?? "(no text)";
            Console.WriteLine($"  [ChatLog]   {msg.Role}: {preview}");
        }

        ChatResponse response = await innerChatClient
            .GetResponseAsync(messages, options, cancellationToken);

        // --- After the LLM call ---
        Console.WriteLine($"  [ChatLog] Received {response.Messages.Count} response message(s).");

        return response;
    }
}

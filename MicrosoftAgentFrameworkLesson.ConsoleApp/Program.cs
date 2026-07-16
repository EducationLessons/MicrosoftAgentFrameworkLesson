using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Lesson 3 — Response Types in the Microsoft Agent Framework      ║
// ║                                                                   ║
// ║  Both streaming and non-streaming responses contain ALL content   ║
// ║  produced by the agent. Not all content is the "result" — the     ║
// ║  response may also include function tool calls, function results, ║
// ║  reasoning text, usage data, and more.                            ║
// ║                                                                   ║
// ║  The .Text property on AgentResponse / AgentResponseUpdate        ║
// ║  aggregates only the TextContent items, giving you a quick way    ║
// ║  to extract the answer.                                           ║
// ╚═══════════════════════════════════════════════════════════════════╝

// ──────────────────────────────────────────────────────────
// 1. Setup — shared by all demos
// ──────────────────────────────────────────────────────────
var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Please set the OPEN_AI_KEY environment variable.");
    return;
}

IChatClient chatClient = new OpenAIClient(apiKey)
    .GetChatClient("gpt-4o")
    .AsIChatClient();

ChatClientAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
{
    Name = "WeatherExpert",
    Description = "An AI assistant that provides weather information and travel tips.",
    ChatOptions = new ChatOptions
    {
        Instructions = """
                       You are a friendly weather and travel assistant.
                       When asked about weather, provide a realistic forecast.
                       When asked about travel tips, give 3-5 concise bullet points.
                       Always keep responses short and informative.
                       """
    }
});

const string prompt = "What is the weather like in Amsterdam?";

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  DEMO 1 — Non-Streaming: AgentResponse                           ║
// ║                                                                   ║
// ║  RunAsync returns a single AgentResponse object once the entire   ║
// ║  generation is complete. This object extends ChatResponse.        ║
// ╚═══════════════════════════════════════════════════════════════════╝
Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║  DEMO 1 — Non-Streaming (AgentResponse)  ║");
Console.WriteLine("╚══════════════════════════════════════════╝\n");

AgentResponse response = await agent.RunAsync(prompt);

// ── 1a. The simplest way: use .Text ─────────────────────
// .Text aggregates all TextContent items from all messages.
// This is the recommended way to get the "answer" from the agent.
Console.WriteLine("── 1a. response.Text (aggregated result) ──");
Console.WriteLine(response.Text);

// ── 1b. Messages collection ─────────────────────────────
// response.Messages gives you every ChatMessage the agent produced.
// Typically there is 1 assistant message, but there can be more
// (e.g., when the agent makes tool calls then gets results back).
Console.WriteLine("\n── 1b. response.Messages ──");
Console.WriteLine($"Total messages: {response.Messages.Count}");

foreach (var message in response.Messages)
{
    Console.WriteLine($"\n  Role : {message.Role}");
    Console.WriteLine($"  Items: {message.Contents.Count}");

    foreach (var content in message.Contents)
    {
        // Each content item has a concrete type. Pattern-match to inspect:
        switch (content)
        {
            case TextContent tc:
                Console.WriteLine($"    ├─ TextContent        : {Truncate(tc.Text, 100)}");
                break;
            case FunctionCallContent fc:
                Console.WriteLine($"    ├─ FunctionCallContent: {fc.Name}({fc.Arguments})");
                break;
            case FunctionResultContent fr:
                Console.WriteLine($"    ├─ FunctionResultContent: {Truncate(fr.Result?.ToString())}");
                break;
            case UsageContent uc:
                Console.WriteLine(
                    $"    ├─ UsageContent       : In={uc.Details.InputTokenCount}, Out={uc.Details.OutputTokenCount}");
                break;
            default:
                Console.WriteLine($"    ├─ {content.GetType().Name}");
                break;
        }
    }
}

// ── 1c. Manually aggregating TextContent (what .Text does internally) ──
Console.WriteLine("\n── 1c. Manual TextContent aggregation ──");
var manualText = new StringBuilder();
foreach (var msg in response.Messages)
{
    foreach (var content in msg.Contents)
    {
        if (content is TextContent textContent)
        {
            manualText.Append(textContent.Text);
        }
    }
}

Console.WriteLine(manualText.ToString());
Console.WriteLine($"\nMatches response.Text? {manualText.ToString() == response.Text}");

// ── 1d. Response metadata ───────────────────────────────
// AgentResponse wraps the underlying ChatResponse.
// You can access metadata through the ChatResponse properties.
Console.WriteLine("\n── 1d. Response Metadata ──");
Console.WriteLine($"  CreatedAt    : {response.CreatedAt}");
Console.WriteLine($"  ResponseId   : {response.ResponseId}");

// ── 1e. Token usage ─────────────────────────────────────
if (response.Usage is { } usage)
{
    Console.WriteLine("\n── 1e. Token Usage ──");
    Console.WriteLine($"  InputTokens  : {usage.InputTokenCount}");
    Console.WriteLine($"  OutputTokens : {usage.OutputTokenCount}");
    Console.WriteLine($"  TotalTokens  : {usage.TotalTokenCount}");
}

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  DEMO 2 — Streaming: AgentResponseUpdate                         ║
// ║                                                                   ║
// ║  RunStreamingAsync returns an IAsyncEnumerable<AgentResponseUpdate>║
// ║  Each update may carry a text fragment and/or other content items.║
// ║  update.Text gives you just the text portion of that chunk.       ║
// ╚═══════════════════════════════════════════════════════════════════╝
Console.WriteLine("\n\n╔══════════════════════════════════════════════════╗");
Console.WriteLine("║  DEMO 2 — Streaming (AgentResponseUpdate)         ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

// ── 2a. Simple streaming — just print text as it arrives ─
Console.WriteLine("── 2a. Simple streaming with update.Text ──");
await foreach (var update in agent.RunStreamingAsync(prompt))
{
    // update.Text contains only the text portion of this chunk.
    // Many chunks will have empty Text (e.g., metadata-only chunks).
    Console.Write(update.Text);
}

Console.WriteLine(); // newline after streaming completes

// ── 2b. Detailed streaming — inspect every chunk ────────
Console.WriteLine("\n── 2b. Detailed chunk inspection ──\n");

int chunkIndex = 0;
int textChunks = 0;
int nonTextChunks = 0;
var fullText = new StringBuilder();

await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(prompt))
{
    // Accumulate text fragments to build the full result
    if (!string.IsNullOrEmpty(update.Text))
    {
        fullText.Append(update.Text);
        textChunks++;
    }

    // Inspect all content items in this update
    foreach (var content in update.Contents)
    {
        switch (content)
        {
            case TextContent tc:
                // This is the same text as update.Text — already accumulated above
                Console.Write(tc.Text);
                break;

            case FunctionCallContent fc:
                nonTextChunks++;
                Console.Write($"\n  ⚡ [Chunk #{chunkIndex}] FunctionCall → {fc.Name}");
                break;

            case FunctionResultContent fr:
                nonTextChunks++;
                Console.Write($"\n  ✓ [Chunk #{chunkIndex}] FunctionResult → {Truncate(fr.Result?.ToString(), 60)}");
                break;

            case UsageContent uc:
                nonTextChunks++;
                Console.Write(
                    $"\n  📊 [Chunk #{chunkIndex}] Usage → In={uc.Details.InputTokenCount}, Out={uc.Details.OutputTokenCount}");
                break;

            default:
                nonTextChunks++;
                Console.Write($"\n  ? [Chunk #{chunkIndex}] {content.GetType().Name}");
                break;
        }
    }

    // Check for metadata on individual updates
    if (update.CreatedAt is { } createdAt)
    {
        Console.WriteLine($"\n\n  [Stream Metadata]");
        Console.WriteLine($"    CreatedAt    : {createdAt}");
        Console.WriteLine($"    ResponseId   : {update.ResponseId}");
        Console.WriteLine($"    Role         : {update.Role}");
    }

    chunkIndex++;
}

// ── 2c. Summary statistics ──────────────────────────────
Console.WriteLine("\n\n── 2c. Streaming Summary ──");
Console.WriteLine($"  Total chunks received : {chunkIndex}");
Console.WriteLine($"  Text chunks           : {textChunks}");
Console.WriteLine($"  Non-text chunks       : {nonTextChunks}");
Console.WriteLine($"  Assembled text length : {fullText.Length} chars");
Console.WriteLine($"\n  Assembled result:\n{fullText}");

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  DEMO 3 — Comparing Non-Streaming vs Streaming                    ║
// ║                                                                   ║
// ║  Demonstrates that both approaches produce equivalent results     ║
// ║  and how to measure time-to-first-token vs total time.            ║
// ╚═══════════════════════════════════════════════════════════════════╝
Console.WriteLine("\n\n╔══════════════════════════════════════════════════╗");
Console.WriteLine("║  DEMO 3 — Performance Comparison                  ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

const string comparisonPrompt = "Give me 3 travel tips for visiting Amsterdam in winter.";

// Non-streaming timing
var sw = System.Diagnostics.Stopwatch.StartNew();
var nsResponse = await agent.RunAsync(comparisonPrompt);
sw.Stop();
var nonStreamingMs = sw.ElapsedMilliseconds;

Console.WriteLine($"Non-streaming total time: {nonStreamingMs} ms");
Console.WriteLine($"Result: {Truncate(nsResponse.Text, 120)}\n");

// Streaming timing (time-to-first-token + total)
sw.Restart();
long firstTokenMs = 0;
var streamResult = new StringBuilder();

await foreach (var update in agent.RunStreamingAsync(comparisonPrompt))
{
    if (!string.IsNullOrEmpty(update.Text))
    {
        if (firstTokenMs == 0)
        {
            firstTokenMs = sw.ElapsedMilliseconds;
        }

        streamResult.Append(update.Text);
    }
}

sw.Stop();
var streamingTotalMs = sw.ElapsedMilliseconds;

Console.WriteLine($"Streaming time-to-first-token: {firstTokenMs} ms");
Console.WriteLine($"Streaming total time: {streamingTotalMs} ms");
Console.WriteLine($"Result: {Truncate(streamResult.ToString(), 120)}");

Console.WriteLine("\n── Key Takeaway ──");
Console.WriteLine("Both approaches deliver the same content.");
Console.WriteLine("Non-streaming is simpler but the user waits for the full response.");
Console.WriteLine("Streaming shows content immediately (lower perceived latency).");

// ──────────────────────────────────────────────────────────
// Helper to keep console output readable
// ──────────────────────────────────────────────────────────
static string? Truncate(string? text, int maxLength = 80)
    => text?.Length > maxLength ? string.Concat(text.AsSpan(0, maxLength), "...") : text;

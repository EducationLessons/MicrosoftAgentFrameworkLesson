using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Demonstrates SIMPLE (no-argument) MCP prompts.
///
/// Key points:
/// - The class is decorated with [McpServerPromptType].
/// - Each method is decorated with [McpServerPrompt] and should have a [Description].
/// - Returning a single ChatMessage is the simplest form — just wrap a role + text string.
/// - Returning IEnumerable&lt;ChatMessage&gt; lets you seed a multi-turn conversation starter
///   so the client already has an assistant "turn" ready before the user types anything.
/// - ChatRole values: ChatRole.User, ChatRole.Assistant, ChatRole.System.
/// </summary>
[McpServerPromptType]
internal class BasicPrompts
{
    // ── Single-message prompt ─────────────────────────────────────────────────
    // Returns one ChatMessage that the client inserts as the first user turn.

    [McpServerPrompt]
    [Description("A friendly greeting that opens a general-purpose help conversation.")]
    public static ChatMessage Greeting()
        => new(ChatRole.User, "Hello! How can you help me today?");

    // ── System + user prompt pair ─────────────────────────────────────────────
    // Returning multiple messages lets you prime the model with a system instruction
    // followed by the opening user message.

    [McpServerPrompt]
    [Description("Opens a conversation in which the assistant acts as a concise summariser.")]
    public static IEnumerable<ChatMessage> SummariserMode() =>
    [
        new(ChatRole.System,    "You are a concise summariser. Always reply in 3 bullet points or fewer."),
        new(ChatRole.User,      "I'm ready. Please summarise the next piece of text I send you."),
        new(ChatRole.Assistant, "Sure — go ahead and paste the text you'd like me to summarise.")
    ];

    // ── Brainstorming starter ─────────────────────────────────────────────────

    [McpServerPrompt]
    [Description("Opens a brainstorming session with the model acting as a creative partner.")]
    public static IEnumerable<ChatMessage> Brainstorm() =>
    [
        new(ChatRole.System,    "You are a creative partner. Generate diverse, unconventional ideas."),
        new(ChatRole.User,      "Let's brainstorm. I'll describe a problem and you'll suggest ideas."),
        new(ChatRole.Assistant, "Great! Describe the problem or topic and I'll suggest several fresh angles.")
    ];

    // ── Explain-like-I'm-five starter ─────────────────────────────────────────

    [McpServerPrompt]
    [Description("Asks the assistant to explain any topic in the simplest possible terms.")]
    public static ChatMessage ExplainSimply()
        => new(ChatRole.User, "Please explain the next concept I give you as if I were five years old.");
}

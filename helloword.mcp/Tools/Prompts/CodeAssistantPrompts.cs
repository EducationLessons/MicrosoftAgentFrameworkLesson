using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Demonstrates prompts WITH ARGUMENTS for software-development workflows.
///
/// Key points:
/// - Parameters decorated with [Description] become documented prompt arguments
///   that clients can expose in their UI.
/// - The parameters are plain strings — the SDK handles argument passing automatically.
/// - Returning IEnumerable&lt;ChatMessage&gt; lets you seed both a user turn and a
///   pre-filled assistant acknowledgement so the model knows its role immediately.
/// - Interpolated strings inside ChatMessage give full control over the prompt body.
/// </summary>
[McpServerPromptType]
internal class CodeAssistantPrompts
{
    // ── Code review ───────────────────────────────────────────────────────────

    [McpServerPrompt]
    [Description("Generates a thorough code-review prompt for a given language and code snippet.")]
    public static IEnumerable<ChatMessage> CodeReview(
        [Description("The programming language (e.g. C#, Python, TypeScript)")] string language,
        [Description("The code snippet to review")] string code) =>
    [
        new(ChatRole.User,
            $"""
            Please review the following {language} code and comment on:
            1. Correctness — logic errors, edge cases, null handling
            2. Style — naming, formatting, idiomatic patterns for {language}
            3. Performance — obvious inefficiencies or unnecessary allocations
            4. Security — potential vulnerabilities (e.g. injection, overflow)

            ```{language}
            {code}
            ```
            """),
        new(ChatRole.Assistant,
            $"I'll review the {language} code now and address each of the four areas you listed.")
    ];

    // ── Bug explanation ───────────────────────────────────────────────────────

    [McpServerPrompt]
    [Description("Asks the assistant to explain and fix a bug in a code snippet.")]
    public static IEnumerable<ChatMessage> ExplainBug(
        [Description("The programming language")] string language,
        [Description("The buggy code")] string code,
        [Description("The error message or unexpected behaviour observed")] string errorMessage) =>
    [
        new(ChatRole.User,
            $"""
            I have the following {language} code that produces an error:

            ```{language}
            {code}
            ```

            Error / unexpected behaviour:
            > {errorMessage}

            Please:
            1. Explain the root cause of the bug in plain language.
            2. Show a corrected version of the code.
            3. Suggest how to prevent this class of bug in the future.
            """),
        new(ChatRole.Assistant,
            "Let me analyse the error, identify the root cause, and provide a corrected version.")
    ];

    // ── Unit-test generation ──────────────────────────────────────────────────

    [McpServerPrompt]
    [Description("Generates a prompt asking the assistant to write unit tests for a function.")]
    public static IEnumerable<ChatMessage> GenerateTests(
        [Description("The programming language")] string language,
        [Description("The function or class to test")] string code,
        [Description("The test framework to use (e.g. xUnit, pytest, Jest)")] string testFramework) =>
    [
        new(ChatRole.User,
            $"""
            Write unit tests for the following {language} code using {testFramework}:

            ```{language}
            {code}
            ```

            Requirements:
            - Cover the happy path and at least two edge cases.
            - Use descriptive test names that explain what is being tested.
            - Add a short comment above each test explaining its purpose.
            """),
        new(ChatRole.Assistant,
            $"I'll write {testFramework} tests covering normal usage, boundary conditions, and edge cases.")
    ];

    // ── Documentation generation ──────────────────────────────────────────────

    [McpServerPrompt]
    [Description("Asks the assistant to generate documentation for a public API or function.")]
    public static ChatMessage GenerateDocs(
        [Description("The programming language")] string language,
        [Description("The public API / function / class to document")] string code) =>
        new(ChatRole.User,
            $"""
            Generate complete documentation for the following {language} code:

            ```{language}
            {code}
            ```

            Include:
            - A one-sentence summary.
            - Parameter descriptions.
            - Return-value description.
            - One usage example.
            Use the idiomatic doc-comment style for {language} (e.g. XML docs for C#, JSDoc for JS).
            """);
}

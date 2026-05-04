using Microsoft.Extensions.AI;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text;

/// <summary>
/// Demonstrates RICH-CONTENT prompts using PromptMessage.
///
/// Key points:
/// - PromptMessage (from ModelContextProtocol.Protocol) is used instead of ChatMessage when
///   you need protocol-specific content blocks such as EmbeddedResourceBlock.
/// - Each PromptMessage has a Role (Role.User / Role.Assistant) and a single Content
///   property of type ContentBlock.
/// - To embed a text document: use EmbeddedResourceBlock { Resource = new TextResourceContents { ... } }
/// - To embed binary data: use EmbeddedResourceBlock { Resource = BlobResourceContents.FromBytes(...) }
/// - To embed an image: use DataContent (Microsoft.Extensions.AI) — the SDK maps image/* MIME types
///   automatically to ImageContentBlock.
/// - You can mix ChatMessage (for text) and PromptMessage (for resources) by returning the common
///   base type PromptMessage, or by returning ChatMessage for the text parts.
/// </summary>
[McpServerPromptType]
internal class RichContentPrompts
{
    // ── Embedded text document ────────────────────────────────────────────────
    // Shows how to include an in-process "file" as an EmbeddedResourceBlock so the
    // client (and model) can see the full document text attached to the prompt.

    [McpServerPrompt]
    [Description("Attaches a sample policy document and asks the assistant to summarise it.")]
    public static IEnumerable<PromptMessage> ReviewDocument(
        [Description("The document ID to review (try: privacy-policy, terms-of-service)")] string documentId)
    {
        string content = LoadDocument(documentId);
        return
        [
            new PromptMessage
            {
                Role = Role.User,
                Content = new TextContentBlock { Text = $"Please summarise the following document (id: {documentId}):" }
            },
            new PromptMessage
            {
                Role = Role.User,
                Content = new EmbeddedResourceBlock
                {
                    Resource = new TextResourceContents
                    {
                        Uri      = $"docs://documents/{documentId}",
                        MimeType = "text/plain",
                        Text     = content
                    }
                }
            }
        ];
    }

    // ── Image analysis ────────────────────────────────────────────────────────
    // Returns ChatMessage with DataContent — the SDK maps image/png to ImageContentBlock.

    [McpServerPrompt]
    [Description("Attaches a sample PNG image and asks the assistant to analyse it.")]
    public static IEnumerable<ChatMessage> AnalyzeImage(
        [Description("Instructions for the analysis (e.g. 'Describe the colours used')")] string instructions)
    {
        byte[] imageBytes = GenerateSamplePng();
        return
        [
            new ChatMessage(ChatRole.User,
            [
                new TextContent($"Please analyse this image: {instructions}"),
                new DataContent(imageBytes, "image/png")
            ])
        ];
    }

    // ── Binary resource (PDF simulation) ─────────────────────────────────────
    // Shows BlobResourceContents.FromBytes for non-text binary payloads.

    [McpServerPrompt]
    [Description("Attaches a simulated PDF report and asks the assistant to extract key figures.")]
    public static IEnumerable<PromptMessage> ExtractReportFigures(
        [Description("Report name (try: q1-revenue, annual-summary)")] string reportName)
    {
        byte[] pdfBytes = GenerateSamplePdf(reportName);
        return
        [
            new PromptMessage
            {
                Role    = Role.User,
                Content = new TextContentBlock { Text = $"Extract all key financial figures from the report '{reportName}':" }
            },
            new PromptMessage
            {
                Role    = Role.User,
                Content = new EmbeddedResourceBlock
                {
                    Resource = BlobResourceContents.FromBytes(pdfBytes, $"data://{reportName}.pdf", "application/pdf")
                }
            }
        ];
    }

    // ── Multi-turn conversation with an embedded resource ─────────────────────
    // Demonstrates mixing plain text turns with an embedded resource turn.

    [McpServerPrompt]
    [Description("Seeds a translation conversation with an embedded source text to translate.")]
    public static IEnumerable<PromptMessage> TranslateDocument(
        [Description("Target language (e.g. French, German, Spanish)")] string targetLanguage,
        [Description("Document ID to translate (try: welcome-message, faq)")] string documentId)
    {
        string content = LoadDocument(documentId);
        return
        [
            new PromptMessage
            {
                // Note: ModelContextProtocol's Role enum has only User and Assistant.
                // System-level instructions are expressed as a User turn here.
                Role    = Role.User,
                Content = new TextContentBlock { Text = $"You are a professional translator. Translate the provided text to {targetLanguage} preserving tone and formatting." }
            },
            new PromptMessage
            {
                Role    = Role.User,
                Content = new TextContentBlock { Text = $"Please translate the following document to {targetLanguage}:" }
            },
            new PromptMessage
            {
                Role    = Role.User,
                Content = new EmbeddedResourceBlock
                {
                    Resource = new TextResourceContents
                    {
                        Uri      = $"docs://documents/{documentId}",
                        MimeType = "text/plain",
                        Text     = content
                    }
                }
            },
            new PromptMessage
            {
                Role    = Role.Assistant,
                Content = new TextContentBlock { Text = $"I'll translate the document to {targetLanguage} now." }
            }
        ];
    }

    // ── Helpers (simulate loading documents / generating binary content) ──────

    private static string LoadDocument(string id) => id switch
    {
        "privacy-policy" =>
            """
            Privacy Policy (v2.1)
            We collect only the data necessary to provide our service.
            Data is never sold to third parties.
            Users may request deletion of their data at any time by contacting support@example.com.
            Cookies are used solely for session management.
            """,
        "terms-of-service" =>
            """
            Terms of Service (v1.4)
            By using this service you agree to our acceptable-use policy.
            Accounts that violate community guidelines will be suspended.
            We reserve the right to update these terms with 30 days' notice.
            """,
        "welcome-message" =>
            "Welcome to our platform! We're thrilled to have you on board. Explore our features and reach out if you need help.",
        "faq" =>
            """
            FAQ
            Q: How do I reset my password?  A: Use the 'Forgot password' link on the sign-in page.
            Q: How do I cancel my subscription?  A: Visit Account → Billing → Cancel plan.
            Q: Is my data encrypted?  A: Yes, all data is encrypted at rest and in transit.
            """,
        _ => $"[Document '{id}' not found — this is placeholder content for demonstration purposes.]"
    };

    /// <summary>
    /// Returns a minimal 1×1 white pixel PNG (67 bytes) for demo purposes.
    /// A real implementation would load an actual image file.
    /// </summary>
    private static byte[] GenerateSamplePng() =>
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53,
        0xDE, 0x00, 0x00, 0x00, 0x0C, 0x49, 0x44, 0x41, 0x54, 0x08, 0xD7, 0x63, 0xF8, 0xCF, 0xC0, 0x00,
        0x00, 0x00, 0x02, 0x00, 0x01, 0xE2, 0x21, 0xBC, 0x33, 0x00, 0x00, 0x00, 0x00, 0x49, 0x45, 0x4E,
        0x44, 0xAE, 0x42, 0x60, 0x82
    ];

    /// <summary>
    /// Returns simulated PDF bytes (just UTF-8 text prefixed with %PDF- for demo purposes).
    /// A real implementation would generate or load an actual PDF.
    /// </summary>
    private static byte[] GenerateSamplePdf(string reportName) =>
        Encoding.UTF8.GetBytes(
            $"%PDF-1.4 (simulated)\nReport: {reportName}\nRevenue Q1: $1,200,000\nExpenses Q1: $850,000\nNet Profit Q1: $350,000\n");
}

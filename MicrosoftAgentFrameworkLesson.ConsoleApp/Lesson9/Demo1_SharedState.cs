using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9;

/// <summary>
/// Demo: Shared State in Middleware — Banking Loan Inquiry scenario
///
/// A bank's loan-inquiry agent is wrapped with two middleware components
/// that share a LoanRequestContext object to coordinate audit logging:
///
///   AuditLogMiddleware (outermost — runs first)
///     └─ CorrelationStampMiddleware (innermost — stamps ID before agent)
///         └─ baseAgent (loan advisor)
///
/// CorrelationStampMiddleware assigns a unique correlation ID and records
/// the inquiry time in the shared context before the agent runs.
/// AuditLogMiddleware reads that same context after the agent responds
/// and writes a structured audit log entry for compliance.
/// </summary>
public static class Demo1_SharedState
{
    /// <summary>Shared state container — one instance per agent session.</summary>
    sealed class LoanRequestContext
    {
        public string CorrelationId { get; set; } = string.Empty;
        public int InquiryCount { get; set; }
        public DateTimeOffset LastInquiryAt { get; set; }
    }

    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo: Shared State — Loan Inquiry Agent ===");
        Console.WriteLine();

        AIAgent baseAgent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a bank loan advisor. Answer questions about mortgage and personal loan eligibility criteria concisely.",
                name: "LoanAdvisor");

        // Shared state — both middleware methods close over this instance.
        var ctx = new LoanRequestContext();

        // CorrelationStampMiddleware: stamps a unique correlation ID and
        // records the inquiry timestamp BEFORE the agent runs.
        async Task<AgentResponse> CorrelationStampMiddleware(
            IEnumerable<ChatMessage> messages,
            AgentSession? session,
            AgentRunOptions? options,
            AIAgent innerAgent,
            CancellationToken ct)
        {
            ctx.CorrelationId = Guid.NewGuid().ToString("N")[..12].ToUpper();
            ctx.InquiryCount++;
            ctx.LastInquiryAt = DateTimeOffset.UtcNow;

            Console.WriteLine($"  [Correlation] ID={ctx.CorrelationId}  inquiry=#{ctx.InquiryCount}");

            return await innerAgent.RunAsync(messages, session, options, ct)
                .ConfigureAwait(false);
        }

        // AuditLogMiddleware: reads the correlation ID written by CorrelationStampMiddleware
        // and (after the agent responds) writes a compliance audit entry.
        async Task<AgentResponse> AuditLogMiddleware(
            IEnumerable<ChatMessage> messages,
            AgentSession? session,
            AgentRunOptions? options,
            AIAgent innerAgent,
            CancellationToken ct)
        {
            AgentResponse response = await innerAgent
                .RunAsync(messages, session, options, ct)
                .ConfigureAwait(false);

            // ctx.CorrelationId was already written by CorrelationStampMiddleware.
            Console.WriteLine($"  [AuditLog]   ID={ctx.CorrelationId}  at={ctx.LastInquiryAt:O}  status=OK");

            return response;
        }

        // CorrelationStampMiddleware is innermost; AuditLogMiddleware is outermost.
        AIAgent loanAgent = baseAgent
            .AsBuilder()
                .Use(runFunc: CorrelationStampMiddleware, runStreamingFunc: null)
                .Use(runFunc: AuditLogMiddleware, runStreamingFunc: null)
            .Build();

        // Inquiry 1
        Console.WriteLine("Customer: What is the minimum credit score for a personal loan?");
        AgentResponse r1 = await loanAgent.RunAsync(
            "What is the minimum credit score for a personal loan?");
        Console.WriteLine($"Advisor: {r1.Text}");
        Console.WriteLine();

        // Inquiry 2
        Console.WriteLine("Customer: What documents are required for a mortgage application?");
        AgentResponse r2 = await loanAgent.RunAsync(
            "What documents are required for a mortgage application?");
        Console.WriteLine($"Advisor: {r2.Text}");
        Console.WriteLine();

        Console.WriteLine($"Session summary: {ctx.InquiryCount} inquiries processed.");
    }
}

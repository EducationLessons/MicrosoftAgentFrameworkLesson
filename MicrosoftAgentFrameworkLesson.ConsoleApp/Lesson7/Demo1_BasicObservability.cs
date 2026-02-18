using Microsoft.Agents.AI;
using Microsoft.Extensions.Logging;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson7;

/// <summary>
/// DEMO 1 — Agent Observability with .NET Aspire
///
/// Sends a single prompt to an instrumented agent and demonstrates
/// that the following telemetry flows to the .NET Aspire Dashboard:
///
///   Traces
///     invoke_agent ObservabilityDemoAgent  ← top-level agent span
///       chat gpt-4o                        ← model call span (child)
///
///   Metrics
///     gen_ai.client.operation.duration     ← how long the model call took
///     gen_ai.client.token.usage            ← input and output token counts
///
///   Logs
///     Debug/Information log records from Microsoft.Agents.AI and
///     Microsoft.Extensions.AI routed to the Aspire Dashboard via OTLP.
///
/// Prerequisites:
///   • Start the project via the AppHost (dotnet run --project AppHost).
///     Aspire injects OTEL_EXPORTER_OTLP_ENDPOINT automatically.
///   • Set the OPEN_AI_KEY environment variable (or user secrets).
/// </summary>
public static class Demo1_BasicObservability
{
    public static async Task RunAsync(ObservabilitySetup setup)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 1 — Agent Observability with Aspire     ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        // Check whether Aspire injected the OTLP endpoint
        var otlpEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT");
        if (string.IsNullOrWhiteSpace(otlpEndpoint))
        {
            Console.WriteLine("[WARNING] OTEL_EXPORTER_OTLP_ENDPOINT is not set.");
            Console.WriteLine("          Start the app via the Aspire AppHost to see telemetry");
            Console.WriteLine("          in the Aspire Dashboard (http://localhost:18888).\n");
        }
        else
        {
            Console.WriteLine($"[OK] OTLP endpoint: {otlpEndpoint}");
            Console.WriteLine("     Open http://localhost:18888 in a browser to see telemetry.\n");
        }

        // Create an application logger so that our own log lines
        // are also sent to Aspire via the OpenTelemetry log provider
        var logger = setup.LoggerFactory.CreateLogger<Demo1_BasicObservability_Marker>();

        // Create the instrumented agent (see ObservabilitySetup.CreateAgent)
        AIAgent agent = setup.CreateAgent();

        // A session keeps conversation history across turns
        AgentSession session = await agent.CreateSessionAsync();

        const string prompt = "Explain what OpenTelemetry is in two sentences.";

        Console.WriteLine($"Prompt : {prompt}\n");
        logger.LogInformation("Sending prompt to agent: {Prompt}", prompt);

        // RunAsync emits:
        //   • "invoke_agent ObservabilityDemoAgent" trace span
        //   • "chat gpt-4o" child span with token usage attributes
        //   • gen_ai.client.operation.duration and gen_ai.client.token.usage metrics
        AgentResponse response = await agent.RunAsync(prompt, session);

        Console.WriteLine($"Response:\n{response.Text}\n");
        logger.LogInformation("Agent response received ({Tokens} output tokens)",
            response.Usage?.OutputTokenCount ?? 0);

        Console.WriteLine("\n✓ Demo 1 completed.");
        Console.WriteLine("  Check the Aspire Dashboard for:");
        Console.WriteLine("    • Traces  → invoke_agent / chat spans");
        Console.WriteLine("    • Metrics → gen_ai.client.operation.duration, gen_ai.client.token.usage");
        Console.WriteLine("    • Logs    → structured log entries from this demo");
    }
}

// Marker type used only as the category name for ILogger<T>
file sealed class Demo1_BasicObservability_Marker;

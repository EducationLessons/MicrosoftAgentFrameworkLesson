using MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson7;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Lesson 7 — Observability with OpenTelemetry and .NET Aspire      ║
// ║                                                                   ║
// ║  This lesson demonstrates how to instrument an agent with         ║
// ║  OpenTelemetry and forward traces, metrics, and logs to the       ║
// ║  .NET Aspire Dashboard.                                           ║
// ║                                                                   ║
// ║  Key concepts:                                                    ║
// ║    • UseOpenTelemetry() on the IChatClient pipeline               ║
// ║    • WithOpenTelemetry() on the AIAgent                           ║
// ║    • OTLP exporter → Aspire Dashboard                            ║
// ║    • Traces: invoke_agent, chat spans                             ║
// ║    • Metrics: token usage, operation duration                     ║
// ║    • Logs: structured log records via ILoggerFactory              ║
// ╚═══════════════════════════════════════════════════════════════════╝

// ObservabilitySetup owns the TracerProvider, MeterProvider and LoggerFactory.
// "using" ensures they are flushed and disposed before the process exits
// so that no telemetry data is lost.
using var setup = new ObservabilitySetup();

await Demo1_BasicObservability.RunAsync(setup);

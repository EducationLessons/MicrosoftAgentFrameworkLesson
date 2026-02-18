using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using OpenAI;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson7;

/// <summary>
/// Sets up OpenTelemetry providers (traces, metrics, logs) and creates an
/// instrumented agent. Uses the OTLP exporter so that all telemetry is
/// forwarded to the .NET Aspire Dashboard automatically when the app is
/// started via the AppHost (Aspire injects OTEL_EXPORTER_OTLP_ENDPOINT).
///
/// Implement IDisposable so that TracerProvider and MeterProvider are
/// flushed and shut down cleanly before the process exits.
/// </summary>
public sealed class ObservabilitySetup : IDisposable
{
    /// <summary>Activity source name used for OTel source registration and agent instrumentation.</summary>
    public const string SourceName = "MicrosoftAgentFrameworkLesson";

    private readonly TracerProvider _tracerProvider;
    private readonly MeterProvider _meterProvider;

    public ILoggerFactory LoggerFactory { get; }

    public ObservabilitySetup()
    {
        var resource = ResourceBuilder
            .CreateDefault()
            .AddService(serviceName: SourceName);

        // ── Traces ──────────────────────────────────────────────────────────
        // AddSource registers the activity sources we want to capture:
        //   • SourceName                     → spans we emit ourselves
        //   • *Microsoft.Extensions.AI       → chat-client level spans (model calls)
        //   • *Microsoft.Extensions.Agents*  → agent-level spans (invoke_agent, execute_tool)
        // AddOtlpExporter reads OTEL_EXPORTER_OTLP_ENDPOINT from the environment.
        _tracerProvider = Sdk.CreateTracerProviderBuilder()
            .SetResourceBuilder(resource)
            .AddSource(SourceName)
            .AddSource("*Microsoft.Extensions.AI")
            .AddSource("*Microsoft.Extensions.Agents*")
            .AddOtlpExporter()
            .Build();

        // ── Metrics ─────────────────────────────────────────────────────────
        // AddMeter("*Microsoft.Agents.AI") captures the Agent Framework meters:
        //   • gen_ai.client.operation.duration  (model call duration)
        //   • gen_ai.client.token.usage         (input/output token counts)
        _meterProvider = Sdk.CreateMeterProviderBuilder()
            .SetResourceBuilder(resource).AddMeter(SourceName)
            .AddMeter("*Microsoft.Agents.AI")
            .AddOtlpExporter()
            .Build();


        // ── Logs ─────────────────────────────────────────────────────────────
        // AddOpenTelemetry routes .NET ILogger output through the OTel SDK
        // so that structured log records appear in the Aspire Dashboard.
        // AddOtlpExporter() is in the OpenTelemetry.Logs namespace.
        LoggerFactory = Microsoft.Extensions.Logging.LoggerFactory.Create(logging =>
        {
            logging
                .SetMinimumLevel(LogLevel.Debug)
                .AddOpenTelemetry(otel =>
                {
                    otel.SetResourceBuilder(resource);
                    otel.IncludeFormattedMessage = true;
                    otel.IncludeScopes = true;
                    otel.AddOtlpExporter();   // OpenTelemetry.Logs namespace
                });
        });
    }

    /// <summary>
    /// Creates an agent wrapped with OpenTelemetry instrumentation via
    /// <see cref="AIAgentBuilder.UseOpenTelemetry"/>.
    ///
    /// The <see cref="OpenTelemetryAgent"/> wrapper emits these spans:
    ///   • invoke_agent {name}  — top-level span for the full agent turn
    ///   • chat {model}         — child span for each model call
    ///
    /// With <see cref="OpenTelemetryAgent.EnableSensitiveData"/> = true,
    /// the prompt and response text are recorded in the span attributes.
    /// Only enable sensitive data in development environments.
    /// </summary>
    public AIAgent CreateAgent(string modelName = "gpt-4o")
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

        // Build the inner agent (ChatClientAgent backed by OpenAI)
        var innerAgent = new OpenAIClient(apiKey)
            .GetChatClient(modelName)
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "ObservabilityDemoAgent",
                Description = "An agent demonstrating OpenTelemetry observability."
            });

        // Wrap with OpenTelemetry instrumentation using the AIAgentBuilder pipeline
        return new AIAgentBuilder(innerAgent)
            .UseOpenTelemetry(
                sourceName: SourceName,
                configure: otelAgent => otelAgent.EnableSensitiveData = true)
            .Build();
    }

    public void Dispose()
    {
        // Flush remaining telemetry before the process exits
        _tracerProvider.Dispose();
        _meterProvider.Dispose();
        LoggerFactory.Dispose();
    }
}

using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Demonstrates server-side MCP logging via the C# SDK's ILogger integration.
///
/// How it works:
///   1. The SDK injects IMcpServer into tool methods automatically.
///   2. Call server.AsClientLoggerProvider() to get an ILoggerProvider whose
///      messages are forwarded to the connected MCP client as
///      "notifications/message" protocol notifications.
///   3. The client must call SetLoggingLevelAsync() and register a handler for
///      NotificationMethods.LoggingMessageNotification to receive those messages.
///
/// MCP log-level mapping (RFC 5424 → .NET ILogger):
///   MCP debug   → LogDebug
///   MCP info    → LogInformation
///   MCP notice  → (no .NET equivalent — use LogInformation)
///   MCP warning → LogWarning
///   MCP error   → LogError
///   MCP critical→ LogCritical
///   MCP alert   → (no .NET equivalent)
///   MCP emergency → (no .NET equivalent)
///   .NET Trace  → SILENTLY DROPPED — no matching MCP level
/// </summary>
internal class LoggingTools
{
    // -------------------------------------------------------------------------
    // 1. Log at every supported .NET level
    // -------------------------------------------------------------------------

    [McpServerTool]
    [Description(
        "Emits one log message at each .NET ILogger level so the client can observe how " +
        "they map to MCP logging levels. Note: LogTrace messages are silently dropped " +
        "because MCP has no matching level.")]
    public static string LogAtAllLevels(McpServer server)
    {
        // Each tool invocation creates a fresh provider bound to the current session.
        ILoggerProvider loggerProvider = server.AsClientLoggerProvider();
        ILogger logger = loggerProvider.CreateLogger("AllLevelsDemo");

        // Trace → silently dropped (no MCP equivalent)
        logger.LogTrace("TRACE: This message is silently dropped — MCP has no trace level.");

        // Debug → MCP "debug"
        logger.LogDebug("DEBUG: Detailed diagnostic info. Maps to MCP 'debug'.");

        // Information → MCP "info"
        logger.LogInformation("INFO: Normal progress update. Maps to MCP 'info'.");

        // Warning → MCP "warning"
        logger.LogWarning("WARNING: Something unexpected but recoverable. Maps to MCP 'warning'.");

        // Error → MCP "error"
        logger.LogError("ERROR: An operation failed. Maps to MCP 'error'.");

        // Critical → MCP "critical"
        logger.LogCritical("CRITICAL: A system component has failed. Maps to MCP 'critical'.");

        return "Logged one message at each .NET level. " +
               "The client should receive 5 notifications (Trace is dropped).";
    }

    // -------------------------------------------------------------------------
    // 2. Progress reporting with structured log parameters
    // -------------------------------------------------------------------------

    [McpServerTool]
    [Description(
        "Runs a multi-step operation and emits a structured debug log after each step, " +
        "with info logs at start and end. Demonstrates using named placeholders in log " +
        "message templates so the client receives structured data.")]
    public static async Task<string> LogProgressUpdates(
        [Description("Number of steps to simulate (1–20).")] int steps,
        McpServer server,
        CancellationToken cancellationToken)
    {
        steps = Math.Clamp(steps, 1, 20);

        ILoggerProvider loggerProvider = server.AsClientLoggerProvider();
        ILogger logger = loggerProvider.CreateLogger("ProgressLogger");

        logger.LogInformation("Starting operation. TotalSteps={TotalSteps}", steps);

        for (int i = 1; i <= steps; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(150, cancellationToken);

            logger.LogDebug(
                "Step completed. Step={Step}, Total={Total}, PercentDone={PercentDone:F0}%",
                i, steps, (double)i / steps * 100);
        }

        logger.LogInformation("Operation complete. AllStepsProcessed={Steps}", steps);

        return $"Processed {steps} steps successfully. Check client log output.";
    }

    // -------------------------------------------------------------------------
    // 3. Named logger categories
    // -------------------------------------------------------------------------

    [McpServerTool]
    [Description(
        "Creates three loggers with different category names and logs one message each. " +
        "The category name appears in the 'logger' field of the MCP LoggingMessageNotification, " +
        "which lets clients filter or display logs by component.")]
    public static string LogWithNamedCategories(McpServer server)
    {
        ILoggerProvider loggerProvider = server.AsClientLoggerProvider();

        // Category names conventionally match the component or class being logged.
        ILogger dbLogger  = loggerProvider.CreateLogger("Database");
        ILogger apiLogger = loggerProvider.CreateLogger("ApiGateway");
        ILogger cacheLogger = loggerProvider.CreateLogger("CacheLayer");

        dbLogger.LogInformation(
            "Connected to database. Host={Host}, Port={Port}", "db.local", 5432);

        apiLogger.LogWarning(
            "Rate limit approaching. Remaining={Remaining}, ResetAt={ResetAt}",
            12, DateTimeOffset.UtcNow.AddSeconds(30));

        cacheLogger.LogDebug(
            "Cache miss. Key={Key}, TTL={TTL}s", "user:42:profile", 300);

        return "Logged from three different named categories: Database, ApiGateway, CacheLayer. " +
               "Each notification includes the category name in the 'logger' field.";
    }

    // -------------------------------------------------------------------------
    // 4. Escalating severity — simulating a degrading service
    // -------------------------------------------------------------------------

    [McpServerTool]
    [Description(
        "Simulates a service that degrades over time, escalating log severity from " +
        "debug → info → warning → error → critical. Useful for verifying that the " +
        "client's SetLoggingLevelAsync filter works correctly (e.g., set level=warning " +
        "to receive only the last three messages).")]
    public static async Task<string> SimulateServiceDegradation(
        McpServer server,
        CancellationToken cancellationToken)
    {
        ILoggerProvider loggerProvider = server.AsClientLoggerProvider();
        ILogger logger = loggerProvider.CreateLogger("ServiceMonitor");

        logger.LogDebug(
            "Health check passed. CPU={CpuPct}%, Memory={MemPct}%", 12, 34);

        await Task.Delay(200, cancellationToken);

        logger.LogInformation(
            "Increased load detected. RequestsPerSec={Rps}", 850);

        await Task.Delay(200, cancellationToken);

        logger.LogWarning(
            "Response time degraded. P99Latency={LatencyMs}ms (threshold={ThresholdMs}ms)",
            420, 300);

        await Task.Delay(200, cancellationToken);

        logger.LogError(
            "Dependency unavailable. Service={Service}, Retries={Retries}", "PaymentGateway", 3);

        await Task.Delay(200, cancellationToken);

        logger.LogCritical(
            "Service is failing. FailureRate={FailureRate:P0}, Action={Action}",
            0.92, "manual-intervention-required");

        return "Emitted 5 messages escalating from debug to critical. " +
               "Set the client's logging level to 'warning' to receive only the last three.";
    }

    // -------------------------------------------------------------------------
    // 5. Logging exceptions
    // -------------------------------------------------------------------------

    [McpServerTool]
    [Description(
        "Demonstrates logging an exception with LogError(exception, message). " +
        "The exception details (type, message, stack trace) are serialised into " +
        "the 'data' field of the MCP LoggingMessageNotification.")]
    public static string LogException(
        [Description("Message to include in the simulated exception.")] string exceptionMessage,
        McpServer server)
    {
        ILoggerProvider loggerProvider = server.AsClientLoggerProvider();
        ILogger logger = loggerProvider.CreateLogger("ExceptionDemo");

        try
        {
            // Simulate a failure deep in the call stack.
            ThrowNestedError(exceptionMessage);
        }
        catch (Exception ex)
        {
            // Passing the exception as the first argument includes its type, message,
            // and stack trace in the serialized log data sent to the client.
            logger.LogError(ex, "Operation failed. Input={Input}", exceptionMessage);
        }

        return "Exception logged. The client notification's 'data' field contains the exception details.";
    }

    private static void ThrowNestedError(string msg) =>
        throw new InvalidOperationException($"Simulated failure: {msg}");
}

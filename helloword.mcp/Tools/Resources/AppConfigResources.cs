using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

/// <summary>
/// Demonstrates DIRECT (fixed-URI) MCP resources.
///
/// Key points:
/// - Class is decorated with [McpServerResourceType].
/// - Each method is decorated with [McpServerResource(UriTemplate = "...")] using a fixed URI (no placeholders).
/// - Methods that return string have the SDK automatically wrap the value in a TextResourceContents.
/// - MimeType on the attribute tells clients how to interpret the returned text.
/// </summary>
[McpServerResourceType]
internal class AppConfigResources
{
    // ── Direct resource: fixed URI, returns plain string ─────────────────────
    // The SDK wraps the returned string into TextResourceContents automatically.

    [McpServerResource(UriTemplate = "config://app/settings", Name = "App Settings", MimeType = "application/json")]
    [Description("Returns the current application configuration (theme, locale, timeouts).")]
    public static string GetSettings() =>
        JsonSerializer.Serialize(new
        {
            theme = "dark",
            language = "en-US",
            timezone = "UTC",
            sessionTimeoutMinutes = 30,
            maxUploadSizeMb = 50
        }, new JsonSerializerOptions { WriteIndented = true });

    // ── Direct resource: feature flags ───────────────────────────────────────

    [McpServerResource(UriTemplate = "config://app/featureflags", Name = "Feature Flags", MimeType = "application/json")]
    [Description("Returns the state of every feature flag (on/off toggles).")]
    public static string GetFeatureFlags() =>
        JsonSerializer.Serialize(new
        {
            darkModeEnabled = true,
            betaDashboard = false,
            aiAssistant = true,
            exportToPdf = true,
            multiTenancy = false
        }, new JsonSerializerOptions { WriteIndented = true });

    // ── Direct resource: version metadata ────────────────────────────────────

    [McpServerResource(UriTemplate = "config://app/version", Name = "App Version", MimeType = "application/json")]
    [Description("Returns the running application version, build date, and environment.")]
    public static string GetVersion() =>
        JsonSerializer.Serialize(new
        {
            version = "3.2.1",
            buildDate = "2026-05-01",
            environment = "production",
            commitSha = "a1b2c3d4"
        }, new JsonSerializerOptions { WriteIndented = true });
}

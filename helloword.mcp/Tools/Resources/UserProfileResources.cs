using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

/// <summary>
/// Demonstrates TEMPLATE resources for user profiles.
///
/// Key points:
/// - Template resources use RFC 6570 URI templates such as "users://profiles/{id}".
/// - The SDK extracts the placeholder value from the requested URI and passes it
///   as the method parameter with the matching name.
/// - When a resource is not found, throw McpException — the message is forwarded
///   to the client so the consumer knows exactly what went wrong.
/// - Methods that return ResourceContents (e.g. TextResourceContents) give full
///   control over the URI and MIME type embedded in the response.
/// </summary>
[McpServerResourceType]
internal class UserProfileResources
{
    // Simulate a small in-memory user store.
    private record UserProfile(string Id, string Name, string Email, string Role, string JoinedAt);

    private static readonly Dictionary<string, UserProfile> Users = new()
    {
        ["u001"] = new("u001", "Alice Johnson", "alice@example.com", "admin",  "2024-01-15"),
        ["u002"] = new("u002", "Bob Smith",     "bob@example.com",   "editor", "2024-03-22"),
        ["u003"] = new("u003", "Carol White",   "carol@example.com", "viewer", "2025-07-10"),
    };

    // ── Direct resource: list all users ──────────────────────────────────────

    [McpServerResource(UriTemplate = "users://list", Name = "User List", MimeType = "application/json")]
    [Description("Returns a summary list of all registered users.")]
    public static string GetUserList() =>
        JsonSerializer.Serialize(
            Users.Values.Select(u => new { u.Id, u.Name, u.Role }),
            new JsonSerializerOptions { WriteIndented = true });

    // ── Template resource: single user by ID ─────────────────────────────────
    // URI template: users://profiles/{id}
    // The `id` parameter is automatically extracted from the requested URI.

    [McpServerResource(UriTemplate = "users://profiles/{id}", Name = "User Profile")]
    [Description("Returns the full profile of a user by ID (try: u001, u002, u003).")]
    public static TextResourceContents GetProfile(string id)
    {
        if (!Users.TryGetValue(id, out var user))
            throw new McpException($"User not found: '{id}'. Available IDs: {string.Join(", ", Users.Keys)}");

        return new TextResourceContents
        {
            Uri = $"users://profiles/{id}",
            MimeType = "application/json",
            Text = JsonSerializer.Serialize(user, new JsonSerializerOptions { WriteIndented = true })
        };
    }

    // ── Template resource: users filtered by role ─────────────────────────────
    // URI template: users://roles/{role}/members
    // Demonstrates that placeholders can appear anywhere in the URI path.

    [McpServerResource(UriTemplate = "users://roles/{role}/members", Name = "Users by Role")]
    [Description("Returns all users that have the specified role (try: admin, editor, viewer).")]
    public static TextResourceContents GetByRole(string role)
    {
        var members = Users.Values.Where(u => u.Role == role).ToList();

        if (members.Count == 0)
            throw new McpException($"No users with role '{role}'. Available roles: admin, editor, viewer.");

        return new TextResourceContents
        {
            Uri = $"users://roles/{role}/members",
            MimeType = "application/json",
            Text = JsonSerializer.Serialize(members, new JsonSerializerOptions { WriteIndented = true })
        };
    }
}

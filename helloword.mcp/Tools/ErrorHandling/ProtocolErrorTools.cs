using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Demonstrates McpProtocolException: a special subclass that bypasses tool error results entirely.
/// It propagates as a JSON-RPC error response (not IsError = true), signaling a protocol-level
/// problem such as invalid parameters or an unknown resource. The connection stays alive.
///
/// Common McpErrorCodes:
///   InvalidParams  (-32602) — caller sent wrong/missing parameters
///   InvalidRequest (-32600) — request is malformed
///   MethodNotFound (-32601) — tool or method does not exist
///   InternalError  (-32603) — unexpected server-side failure
/// </summary>
internal class ProtocolErrorTools
{
    [McpServerTool]
    [Description("Processes an input string. Throws McpProtocolException with InvalidParams when input is null or empty.")]
    public static string Process(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            // Propagates as a JSON-RPC error: { "code": -32602, "message": "Missing required input" }
            // This is NOT a tool error result — the client sees a protocol-level failure.
            throw new McpProtocolException("Missing required input", McpErrorCode.InvalidParams);
        }

        return $"Processed: {input}";
    }

    [McpServerTool]
    [Description("Fetches a resource by name. Throws McpProtocolException with MethodNotFound for unknown resource names.")]
    public static string FetchResource(string resourceName)
    {
        var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "config", "schema", "manifest" };

        if (!known.Contains(resourceName))
        {
            // JSON-RPC error: { "code": -32601, "message": "Resource 'xyz' is not registered on this server." }
            throw new McpProtocolException(
                $"Resource '{resourceName}' is not registered on this server.",
                McpErrorCode.MethodNotFound);
        }

        return $"Resource '{resourceName}': {{ \"version\": \"1.0\" }}";
    }

    [McpServerTool]
    [Description("Executes a command. Throws McpProtocolException with InvalidRequest when the command structure is malformed.")]
    public static string ExecuteCommand(string command)
    {
        // Expect format: "ACTION:TARGET"
        var parts = command.Split(':', 2);
        if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
        {
            throw new McpProtocolException(
                "Malformed command. Expected format: 'ACTION:TARGET' (e.g., 'READ:file.txt').",
                McpErrorCode.InvalidRequest);
        }

        return $"Executed '{parts[0]}' on target '{parts[1]}'.";
    }
}

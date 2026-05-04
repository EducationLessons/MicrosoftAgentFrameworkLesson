using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Demonstrates tool-level errors: exceptions that are NOT McpException.
/// The server catches them and returns CallToolResult with IsError = true,
/// but the client only sees a generic message like "An error occurred invoking 'X'."
/// Internal exception details are intentionally hidden to avoid leaking server internals.
/// </summary>
internal class ToolErrorTools
{
    [McpServerTool]
    [Description("Divides two numbers. Throws ArgumentException when b is 0, which the client sees as a generic tool error.")]
    public static double Divide(double a, double b)
    {
        if (b == 0)
        {
            // ArgumentException is NOT an McpException.
            // The server catches it and returns IsError = true,
            // but the client receives: "An error occurred invoking 'Divide'."
            throw new ArgumentException("Cannot divide by zero");
        }

        return a / b;
    }

    [McpServerTool]
    [Description("Parses an integer from a string. Throws FormatException on invalid input — client sees a generic error message.")]
    public static int ParseInteger(string value)
    {
        // int.Parse throws FormatException or OverflowException — neither is McpException.
        // Both result in a generic tool error visible to the LLM, allowing it to recover.
        return int.Parse(value);
    }

    [McpServerTool]
    [Description("Reads a file at the given path. Throws IOException on failure — generic tool error returned to client.")]
    public static string ReadFileSafely(string filePath)
    {
        if (!File.Exists(filePath))
        {
            // FileNotFoundException is not McpException — generic error is sent back.
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        return File.ReadAllText(filePath);
    }
}

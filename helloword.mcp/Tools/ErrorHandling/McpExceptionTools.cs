using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Demonstrates McpException: a subclass of Exception that IS recognized by the SDK.
/// When a tool throws McpException (and it is NOT McpProtocolException), the server
/// returns CallToolResult with IsError = true and includes the exception's Message
/// in the error text — so the LLM can read the exact reason and potentially recover.
/// </summary>
internal class McpExceptionTools
{
    [McpServerTool]
    [Description("Looks up a user by ID. Throws McpException when the ID is invalid — the exact message is forwarded to the LLM.")]
    public static string GetUser(int userId)
    {
        if (userId <= 0)
        {
            // McpException message IS included in the tool error result.
            // The LLM sees: "User ID must be a positive integer."
            throw new McpException("User ID must be a positive integer.");
        }

        // Simulate a user lookup
        return $"User #{userId}: John Doe";
    }

    [McpServerTool]
    [Description("Processes an order. Throws McpException with a domain-specific reason the LLM can act on.")]
    public static string ProcessOrder(string orderId, int quantity)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            throw new McpException("Order ID cannot be empty.");

        if (quantity < 1 || quantity > 100)
            throw new McpException($"Quantity must be between 1 and 100. Received: {quantity}");

        return $"Order '{orderId}' processed successfully for {quantity} items.";
    }

    [McpServerTool]
    [Description("Converts a temperature from Celsius to Fahrenheit. Throws McpException for values below absolute zero.")]
    public static double CelsiusToFahrenheit(double celsius)
    {
        const double AbsoluteZeroCelsius = -273.15;

        if (celsius < AbsoluteZeroCelsius)
            throw new McpException($"Temperature {celsius}°C is below absolute zero ({AbsoluteZeroCelsius}°C).");

        return celsius * 9.0 / 5.0 + 32.0;
    }
}

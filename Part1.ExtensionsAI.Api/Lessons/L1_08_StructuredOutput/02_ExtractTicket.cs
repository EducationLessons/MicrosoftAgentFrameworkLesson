using System.ComponentModel;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput;

public static class ExtractTicket
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/extract-ticket", ExtractAsync);
    }

    private static async Task<Ticket> ExtractAsync(string message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatMessage[] messages =
        [
            new(ChatRole.System, "Turn the user's message into an IT help desk ticket."),
            new(ChatRole.User, message)
        ];

        ChatResponse<Ticket> response = await chatClient.GetResponseAsync<Ticket>(messages, cancellationToken: cancellationToken);

        return response.Result;
    }
}

// The model sees the property names, the types and the descriptions.
public record Ticket(
    [property: Description("The problem in one short sentence.")] string Summary,
    TicketPriority Priority,
    [property: Description("The device name, or null if the message does not name one.")] string? DeviceName);

[JsonConverter(typeof(JsonStringEnumConverter<TicketPriority>))]
public enum TicketPriority
{
    Low,
    Normal,
    High
}

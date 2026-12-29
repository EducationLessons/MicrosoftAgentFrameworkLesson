// Serbest yazılmış bir mesajdan, alanları belli bir C# nesnesi (destek kaydı) çıkarır.

using System.ComponentModel;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput.Basics;

public static class ExtractTicket
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/extract-ticket", ExtractAsync);
    }

    private async static Task<Ticket> ExtractAsync(string message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatMessage[] messages =
        [
            new(ChatRole.System, "Kullanıcının mesajını bir BT yardım masası kaydına dönüştür."),
            new(ChatRole.User, message)
        ];

        ChatResponse<Ticket> response = await chatClient.GetResponseAsync<Ticket>(messages, cancellationToken: cancellationToken);

        return response.Result;
    }
}

// Model property adlarını, türleri ve açıklamaları görür.
public record Ticket(
    [property: Description("Tek bir kısa cümleyle sorun.")] string Summary,
    TicketPriority Priority,
    [property: Description("Cihazın adı; mesajda cihaz adı geçmiyorsa null.")] string? DeviceName);

[JsonConverter(typeof(JsonStringEnumConverter<TicketPriority>))]
public enum TicketPriority
{
    Low,
    Normal,
    High
}

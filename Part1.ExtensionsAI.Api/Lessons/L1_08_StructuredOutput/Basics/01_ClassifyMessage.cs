// Modelin cevabını bir enum değeri olarak alır ve böylece bir mesajı sınıflandırır.

using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput.Basics;

public static class ClassifyMessage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/classify-message", ClassifyAsync);
    }

    private async static Task<IResult> ClassifyAsync(string? message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("'message' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Tür argümanı, modele hangi cevaplara izin verildiğini söyler.
        ChatResponse<TicketCategory> response = await chatClient.GetResponseAsync<TicketCategory>(
            $"Bu mesaj hangi BT alanına ait? {message}", cancellationToken: cancellationToken);

        // Text, modelin yazdığı JSON'dur. Result, aynı cevabın C# değeri hâlidir.
        return Results.Ok(new ClassifyMessageResponse(response.Result, response.Text));
    }
}

public record ClassifyMessageResponse(TicketCategory Category, string ModelText);

[JsonConverter(typeof(JsonStringEnumConverter<TicketCategory>))]
public enum TicketCategory
{
    Hardware,
    Software,
    Network,
    Account,
    Other
}

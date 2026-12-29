// Modelin döndürdüğü yapılandırılmış sonucu kullanmadan önce hem biçim hem de iş kuralı açısından kontrol eder.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput.ChecklistSamples;

public static class CheckTheResult
{
    private const int MaxMinutes = 30;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/check-the-result", CreateChecklistAsync);
    }

    private async static Task<IResult> CreateChecklistAsync(
        string problem, int? maxOutputTokens, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var options = new ChatOptions
        {
            Instructions = "Bir ofis çalışanına BT sorununda yardımcı olacak bir kontrol listesi yaz.",
            MaxOutputTokens = maxOutputTokens,
            // Sağlayıcıdan şemayı zorunlu tutmasını ister. Kütüphane bunu varsayılan olarak yapmaz.
            AdditionalProperties = new() { ["strict"] = true }
        };

        ChatResponse<Checklist> response = await chatClient.GetResponseAsync<Checklist>(
            problem, options, cancellationToken: cancellationToken);

        // Kontrol 1: bu gerçekten bir kontrol listesi mi? Result burada hata fırlatırdı, TryGetResult ise false döndürür.
        if (!response.TryGetResult(out Checklist? checklist) || checklist.Steps is not { Count: > 0 })
        {
            return Results.Problem(
                $"Model eksiksiz bir kontrol listesi döndürmedi. Bitiş nedeni: {response.FinishReason}.",
                statusCode: StatusCodes.Status502BadGateway);
        }

        // Kontrol 2: kendi kuralımıza uyuyor mu? Model bu kuralı bilmez.
        int totalMinutes = checklist.Steps.Sum(step => step.Minutes);
        if (totalMinutes > MaxMinutes)
        {
            return Results.Problem(
                $"Kontrol listesi {totalMinutes} dakika sürüyor. Bu sorunu bir teknisyene iletin.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return Results.Ok(checklist);
    }
}

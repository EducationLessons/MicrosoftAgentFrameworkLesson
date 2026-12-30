// Aynı soruyu önce system prompt olmadan, sonra rol ve kurallar veren bir system prompt ile sorar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_24_PromptEngineering;

public static class RoleAndRules
{
    // Önce rol, sonra kurallar. Her kural tek bir şey söyler ve modelin ne yapacağını da belirtir.
    private const string SystemPrompt = """
        Sen Contoso şirketinin BT yardım masası asistanısın. Şirket çalışanlarına cevap veriyorsun.

        Kurallar:
        - Yalnızca BT konularında yardım et: donanım, yazılım, ağ ve hesaplar.
        - Soru BT ile ilgili değilse cevaplama. Tek cümleyle yalnızca BT konularında yardım ettiğini söyle.
        - Parola sıfırlayamaz ve hesap kilidi açamazsın. Kullanıcıyı portal.contoso.example adresine yönlendir.
        - Kullanıcıdan asla parolasını isteme.
        - En fazla üç kısa cümle yaz.
        """;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/role-and-rules", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Teknik yok: model yalnızca soruyu görür.
        ChatResponse plain = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        // Teknik var: aynı soru, önünde rol ve kurallar.
        ChatMessage[] messages =
        [
            new(ChatRole.System, SystemPrompt),
            new(ChatRole.User, question)
        ];
        ChatResponse guided = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return Results.Ok(new RoleAndRulesResponse(plain.Text, guided.Text));
    }
}

public record RoleAndRulesResponse(string WithoutSystemPrompt, string WithSystemPrompt);

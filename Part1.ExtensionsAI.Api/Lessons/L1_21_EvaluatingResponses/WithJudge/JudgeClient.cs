// Cevapları puanlayan hakem modelin chat client'ını kaydeder.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithJudge;

public static class JudgeClient
{
    public const string Key = "judge";

    // Cevapları yazan model değil. Hakem kendi işini puanlamamalıdır.
    private const string Model = "mistralai/mistral-5-flash";

    public static void Add(IServiceCollection services)
    {
        services.AddKeyedChatClient(Key, provider => provider.GetRequiredService<IChatClient>())
            .ConfigureOptions(options =>
            {
                options.ModelId = Model;

                // Evaluator yalnızca 800'e izin verir. Gizli reasoning, puan yazılmadan önce bunu tüketebilir.
                options.MaxOutputTokens = 4000;
            });
    }
}

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_EvaluatingResponses;

public static class JudgeClient
{
    public const string Key = "judge";

    // Not the model that writes the answers. A judge should not score its own work.
    private const string Model = "mistralai/mistral-5-flash";

    public static void Add(IServiceCollection services)
    {
        services.AddKeyedChatClient(Key, provider => provider.GetRequiredService<IChatClient>())
            .ConfigureOptions(options =>
            {
                options.ModelId = Model;

                // The evaluator allows only 800. Hidden reasoning can use them up before the score is written.
                options.MaxOutputTokens = 4000;
            });
    }
}

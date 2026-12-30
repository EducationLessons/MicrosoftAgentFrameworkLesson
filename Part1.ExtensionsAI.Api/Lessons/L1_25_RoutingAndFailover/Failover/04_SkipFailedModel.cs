// FailoverChatClient'tan türeyen kendi sınıfımızı kullanır: hata veren model, sonraki isteklerde atlanır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover.Failover;

public static class SkipFailedModel
{
    public static void AddClient(IServiceCollection services)
    {
        // Singleton: hangi modelin dinlendiği bilgisi istekler arasında korunmalıdır.
        services.AddSingleton(provider => new CooldownFailoverChatClient(
            [
                provider.GetRequiredKeyedService<IChatClient>(ModelClients.Missing),
                provider.GetRequiredKeyedService<IChatClient>(ModelClients.Small)
            ],
            cooldown: TimeSpan.FromSeconds(30),
            provider.GetRequiredService<ILogger<CooldownFailoverChatClient>>()));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/skip-failed-model", AskAsync);
    }

    private async static Task<SkipFailedModelResponse> AskAsync(string question, CooldownFailoverChatClient failover, CancellationToken cancellationToken)
    {
        // İlk istek bozuk modeli dener ve dinlenmeye alır. 30 saniye içindeki sonraki istekler doğrudan ikinci modele gider.
        ChatResponse response = await failover.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new SkipFailedModelResponse(response.ModelId, response.Text, failover.RestingModels);
    }
}

public record SkipFailedModelResponse(string? Model, string Answer, string?[] RestingModels);

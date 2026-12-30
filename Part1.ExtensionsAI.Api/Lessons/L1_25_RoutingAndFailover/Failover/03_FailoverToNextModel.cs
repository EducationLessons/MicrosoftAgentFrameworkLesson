// OrderedFailoverChatClient ile modelleri sırayla dener: ilki hata verirse soruyu sıradaki modele gönderir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover.Failover;

public static class FailoverToNextModel
{
    private const string ClientKey = "1-25-failover-to-next-model";

    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider =>
        {
            // Sıra önemlidir. İlk model mevcut değildir; bu yüzden hep ikincisi cevap vermek zorunda kalır.
            IChatClient[] clientsInOrder =
            [
                provider.GetRequiredKeyedService<IChatClient>(ModelClients.Missing),
                provider.GetRequiredKeyedService<IChatClient>(ModelClients.Small)
            ];

            // İstemciler DI container'a aittir. leaveOpen olmazsa failover istemcisi dispose edilirken onları da dispose eder.
            return new OrderedFailoverChatClient(clientsInOrder, leaveOpen: true);
        });
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/failover-to-next-model", AskAsync);
    }

    private async static Task<FailoverToNextModelResponse> AskAsync(string question, [FromKeyedServices(ClientKey)] IChatClient failover, CancellationToken cancellationToken)
    {
        // try/catch ve döngü yok. Hata, endpoint'e yalnızca bütün modeller başarısız olursa ulaşır.
        ChatResponse response = await failover.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new FailoverToNextModelResponse(response.ModelId, response.Text);
    }
}

public record FailoverToNextModelResponse(string? Model, string Answer);

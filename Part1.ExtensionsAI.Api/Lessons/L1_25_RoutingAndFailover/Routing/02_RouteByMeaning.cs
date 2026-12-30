// SemanticRoutingChatClient ile soruyu anlamına göre yönlendirir: kural yerine örnek cümleler veririz.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover.Routing;

public static class RouteByMeaning
{
    private const string ClientKey = "1-25-route-by-meaning";

    // Güçlü modele gitmesi gereken soruların örnekleri. Router, gelen soruyu bunlarla karşılaştırır.
    private readonly static string[] CodeQuestions =
    [
        "Bu C# kodundaki hatayı bulur musun?",
        "Bu SQL sorgusu neden yavaş çalışıyor?",
        "Bu metodu async olacak şekilde yeniden yaz.",
        "NullReferenceException alıyorum, sebebi ne olabilir?"
    ];

    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider =>
        {
            IChatClient small = provider.GetRequiredKeyedService<IChatClient>(ModelClients.Small);
            IChatClient large = provider.GetRequiredKeyedService<IChatClient>(ModelClients.Large);

            return new SemanticRoutingChatClient(
                provider.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>("embeddings"),
                clientProfiles: new Dictionary<IChatClient, IReadOnlyList<string>> { [large] = CodeQuestions },
                // Hiçbir örneğe yeterince benzemeyen soru ucuz modele gider.
                defaultClient: small,
                // En yakın örnekle cosine similarity bu değerin altındaysa defaultClient seçilir. Varsayılan 0.3'tür;
                // Türkçe metinlerde ilgisiz sorular bile 0.4'e yaklaştığı için burada daha yüksektir.
                scoreThreshold: 0.45f,
                // İstemciler ve embedding üreticisi DI container'a aittir. Router onları dispose etmemelidir.
                leaveOpen: true);
        });
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/route-by-meaning", AskAsync);
    }

    private async static Task<RouteByMeaningResponse> AskAsync(string question, [FromKeyedServices(ClientKey)] IChatClient router, CancellationToken cancellationToken)
    {
        // Router önce soruyu embedding'e çevirir, sonra seçtiği modeli çağırır.
        ChatResponse response = await router.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new RouteByMeaningResponse(response.ModelId, response.Text);
    }
}

public record RouteByMeaningResponse(string? Model, string Answer);

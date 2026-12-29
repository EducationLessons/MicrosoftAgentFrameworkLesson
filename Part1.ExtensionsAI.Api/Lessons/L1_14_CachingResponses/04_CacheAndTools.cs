// Cache'in tool döngüsünün dışında mı içinde mi durduğunun sonucu nasıl değiştirdiğini gösterir.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_CachingResponses;

public static class CacheAndTools
{
    private const string CacheOutsideKey = "cache-outside-tools";
    private const string CacheInsideKey = "cache-inside-tools";

    private readonly static Dictionary<string, int> VacationDays = new() { ["anna"] = 12, ["tom"] = 3 };

    public static void AddClients(IServiceCollection services)
    {
        // Burada yanlış: cache hit son cevabı döndürür ve tool çalışmaz.
        services.AddKeyedChatClient(CacheOutsideKey, provider => provider.GetRequiredService<IChatClient>())
            .UseDistributedCache(configure: cache => cache.CacheKeyAdditionalValues = [CacheOutsideKey])
            .UseFunctionInvocation();

        // Doğru: tool her seferinde çalışır ve sonucu bir sonraki anahtarın parçası olur.
        services.AddKeyedChatClient(CacheInsideKey, provider => provider.GetRequiredService<IChatClient>())
            .UseFunctionInvocation()
            .UseDistributedCache(configure: cache => cache.CacheKeyAdditionalValues = [CacheInsideKey]);
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cache-outside-tools", (string user, [FromKeyedServices(CacheOutsideKey)] IChatClient chatClient, CancellationToken cancellationToken) =>
            AskAsync(user, chatClient, cancellationToken));
        lesson.MapGet("/cache-inside-tools", (string user, [FromKeyedServices(CacheInsideKey)] IChatClient chatClient, CancellationToken cancellationToken) =>
            AskAsync(user, chatClient, cancellationToken));
    }

    private async static Task<CacheAndToolsResponse> AskAsync(string user, IChatClient chatClient, CancellationToken cancellationToken)
    {
        int toolRuns = 0;

        // Tool kullanıcıyı bilir. Mesajlar bilmez, dolayısıyla cache anahtarı da bilmez.
        [Description("Geçerli kullanıcının kalan izin günü sayısını döndürür.")]
        int GetMyVacationDays()
        {
            toolRuns++;
            return VacationDays.GetValueOrDefault(user);
        }

        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(GetMyVacationDays, name: nameof(GetMyVacationDays))] };

        ChatResponse response = await chatClient.GetResponseAsync("Kaç gün iznim kaldı?", options, cancellationToken);

        return new CacheAndToolsResponse(user, toolRuns, response.Text);
    }
}

public record CacheAndToolsResponse(string User, int ToolRuns, string Answer);

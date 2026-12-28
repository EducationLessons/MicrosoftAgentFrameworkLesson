using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_CachingResponses;

public static class CacheAndTools
{
    private const string CacheOutsideKey = "cache-outside-tools";
    private const string CacheInsideKey = "cache-inside-tools";

    private static readonly Dictionary<string, int> VacationDays = new() { ["anna"] = 12, ["tom"] = 3 };

    public static void AddClients(IServiceCollection services)
    {
        // Wrong here: a hit returns the final answer, and the tool does not run.
        services.AddKeyedChatClient(CacheOutsideKey, provider => provider.GetRequiredService<IChatClient>())
            .UseDistributedCache(configure: cache => cache.CacheKeyAdditionalValues = [CacheOutsideKey])
            .UseFunctionInvocation();

        // Right: the tool runs every time, and its result is part of the next key.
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

    private static async Task<CacheAndToolsResponse> AskAsync(string user, IChatClient chatClient, CancellationToken cancellationToken)
    {
        int toolRuns = 0;

        // The tool knows the user. The messages do not, so the cache key does not either.
        [Description("Returns the number of vacation days the current user has left.")]
        int GetMyVacationDays()
        {
            toolRuns++;
            return VacationDays.GetValueOrDefault(user);
        }

        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(GetMyVacationDays, name: nameof(GetMyVacationDays))] };

        ChatResponse response = await chatClient.GetResponseAsync("How many vacation days do I have left?", options, cancellationToken);

        return new CacheAndToolsResponse(user, toolRuns, response.Text);
    }
}

public record CacheAndToolsResponse(string User, int ToolRuns, string Answer);

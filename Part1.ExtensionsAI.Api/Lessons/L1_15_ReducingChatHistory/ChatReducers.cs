using Microsoft.Extensions.AI;

// The two reducers and UseChatReducer are experimental, so the compiler stops the build with MEAI001.
// This is the only file that uses them, and the only file that turns MEAI001 off.
#pragma warning disable MEAI001

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;

public static class ChatReducers
{
    public const string DroppingClient = "dropping";
    public const string SummarizingClient = "summarizing";

    public static void Add(IServiceCollection services)
    {
        // Keeps the system message and the last 5 other messages: two finished turns and the new question.
        services.AddKeyedChatClient(DroppingClient, provider => provider.GetRequiredService<IChatClient>())
            .UseChatReducer(new MessageCountingChatReducer(targetCount: 5));

        // Summarizes when there are more than 5 + 4 messages, and keeps the last 5 as they are.
        services.AddSingleton<IChatReducer>(provider =>
            new SummarizingChatReducer(provider.GetRequiredService<IChatClient>(), targetCount: 5, threshold: 4));

        // Without an argument, UseChatReducer takes the IChatReducer from the services.
        services.AddKeyedChatClient(SummarizingClient, provider => provider.GetRequiredService<IChatClient>())
            .UseChatReducer();
    }
}

// Geçmişi kısaltan iki reducer'ı ve bunları kullanan chat client'ları kaydeder.

using Microsoft.Extensions.AI;

// İki reducer ve UseChatReducer deneyseldir, bu yüzden derleyici build'i MEAI001 ile durdurur.
// Bunları kullanan ve MEAI001'i kapatan tek dosya budur.
#pragma warning disable MEAI001

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_ReducingChatHistory;

public static class ChatReducers
{
    public const string DroppingClient = "dropping";
    public const string SummarizingClient = "summarizing";

    public static void Add(IServiceCollection services)
    {
        // System mesajını ve diğer mesajların son 5'ini tutar: tamamlanmış iki tur ve yeni soru.
        services.AddKeyedChatClient(DroppingClient, provider => provider.GetRequiredService<IChatClient>())
            .UseChatReducer(new MessageCountingChatReducer(targetCount: 5));

        // 5 + 4 mesajdan fazlası olduğunda özetler ve son 5 mesajı olduğu gibi tutar.
        services.AddSingleton<IChatReducer>(provider =>
            new SummarizingChatReducer(provider.GetRequiredService<IChatClient>(), targetCount: 5, threshold: 4));

        // Argüman verilmezse UseChatReducer, IChatReducer'ı servislerden alır.
        services.AddKeyedChatClient(SummarizingClient, provider => provider.GetRequiredService<IChatClient>())
            .UseChatReducer();
    }
}

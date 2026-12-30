// Konuşmanın mesajlarını Redis'e kaydeder ve her çalıştırmadan önce oradan yükler.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using StackExchange.Redis;

namespace Part2.AgentFramework.Api.Lessons.L2_18_PersistingChatHistory;

// Tek bir provider bütün konuşmalara hizmet eder. Bu yüzden konuşma ID'si burada bir alanda değil, session'da durur.
public class RedisChatHistoryProvider(IConnectionMultiplexer redis) : ChatHistoryProvider
{
    private const string ConversationIdKey = "ConversationId";

    // Provider'ın session'da kullandığı anahtarı framework'e bildirir.
    public override IReadOnlyList<string> StateKeys => [ConversationIdKey];

    public static void SetConversationId(AgentSession session, Guid conversationId)
    {
        session.StateBag.SetValue(ConversationIdKey, conversationId.ToString());
    }

    // Agent bunu modeli çağırmadan önce çalıştırır. Dönen mesajlar yeni mesajın önüne eklenir.
    protected async override ValueTask<IEnumerable<ChatMessage>> ProvideChatHistoryAsync(InvokingContext context, CancellationToken cancellationToken = default)
    {
        return await GetMessagesAsync(GetConversationId(context.Session));
    }

    // Agent bunu başarılı bir çalıştırmadan sonra çağırır. Burada yalnızca yeni mesajlar vardır, eskiler yoktur.
    protected async override ValueTask StoreChatHistoryAsync(InvokedContext context, CancellationToken cancellationToken = default)
    {
        RedisValue[] newMessages =
        [
            .. context.RequestMessages.Concat(context.ResponseMessages ?? [])
                .Select(message => (RedisValue)JsonSerializer.Serialize(message, AIJsonUtilities.DefaultOptions))
        ];

        // Mesajları listenin sonuna ekler; liste yoksa Redis onu oluşturur.
        await redis.GetDatabase().ListRightPushAsync(GetKey(GetConversationId(context.Session)), newMessages);
    }

    public async Task<ChatMessage[]> GetMessagesAsync(Guid conversationId)
    {
        RedisValue[] saved = await redis.GetDatabase().ListRangeAsync(GetKey(conversationId));

        return [.. saved.Select(json => JsonSerializer.Deserialize<ChatMessage>(json.ToString(), AIJsonUtilities.DefaultOptions)!)];
    }

    public Task<bool> ExistsAsync(Guid conversationId) => redis.GetDatabase().KeyExistsAsync(GetKey(conversationId));

    // Silinecek bir konuşma yoksa false döndürür.
    public Task<bool> DeleteAsync(Guid conversationId) => redis.GetDatabase().KeyDeleteAsync(GetKey(conversationId));

    private static string GetKey(Guid conversationId) => $"chat:{conversationId}";

    private static Guid GetConversationId(AgentSession? session)
    {
        return Guid.TryParse(session?.StateBag.GetValue<string>(ConversationIdKey), out Guid conversationId)
            ? conversationId
            : throw new InvalidOperationException("Session'da konuşma ID'si yok. Önce SetConversationId'yi çağırın.");
    }
}

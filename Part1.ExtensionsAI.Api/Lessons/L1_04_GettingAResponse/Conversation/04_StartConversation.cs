// Yalnızca system mesajını içeren yeni bir konuşma başlatır ve ID'sini döndürür.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse.Conversation;

public static class StartConversation
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/conversations", Start);
    }

    private static StartConversationResponse Start(ConversationStore store)
    {
        // Yeni geçmişte yalnızca system mesajı bulunur. Model henüz çağrılmaz.
        Guid id = store.Create(new ChatMessage(ChatRole.System, "Sen bir kütüphanecisin. En fazla üç kısa cümleyle cevap ver."));

        return new StartConversationResponse(id);
    }
}

public record StartConversationResponse(Guid ConversationId);

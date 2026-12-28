using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;

public static class StartConversation
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/conversations", Start);
    }

    private static StartConversationResponse Start(ConversationStore store)
    {
        // A new history holds only the system message. The model is not called yet.
        Guid id = store.Create(new ChatMessage(ChatRole.System, "You are a librarian. Answer in at most three short sentences."));

        return new StartConversationResponse(id);
    }
}

public record StartConversationResponse(Guid ConversationId);

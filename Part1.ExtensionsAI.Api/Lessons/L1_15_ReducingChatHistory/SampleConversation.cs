using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;

public static class SampleConversation
{
    // One system message and six finished turns. Every call gets a new list with new messages.
    public static List<ChatMessage> Create()
    {
        return
        [
            new(ChatRole.System, "You are a librarian. Answer in at most three short sentences."),

            new(ChatRole.User, "Hi! I need books for my daughter. She is 9, she loves animals, and she is terrified of spiders."),
            new(ChatRole.Assistant, "Welcome! Animal stories are a great start for a 9-year-old. I will keep spiders out of my suggestions."),

            new(ChatRole.User, "She has already read The Wild Robot. My library card number is 48213."),
            new(ChatRole.Assistant, "Thank you, I found card 48213. Since she knows The Wild Robot, she could continue with the second book, The Wild Robot Escapes."),

            new(ChatRole.User, "Good idea. Do you have it here?"),
            new(ChatRole.Assistant, "Yes, one copy is on shelf J-512 on the second floor. I can hold it for you until Thursday at 18:00."),

            new(ChatRole.User, "Please hold it. How long can we keep it?"),
            new(ChatRole.Assistant, "It is on hold for you. You can keep it for 21 days and renew it two times. A late book costs 25 cents per day."),

            new(ChatRole.User, "Do you also have reading events for children?"),
            new(ChatRole.Assistant, "Yes, there is a reading hour every Saturday at 11:00 in the children's room. It is free, and she can bring her own book."),

            new(ChatRole.User, "Can I come with her, or do parents wait outside?"),
            new(ChatRole.Assistant, "Parents are welcome to stay. There are chairs at the back of the room, and coffee is available on the first floor.")
        ];
    }
}

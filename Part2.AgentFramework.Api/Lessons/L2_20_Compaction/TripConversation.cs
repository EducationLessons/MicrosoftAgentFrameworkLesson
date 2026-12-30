// Üç örneğin de kullandığı aynı konuşmayı yürütür ve her turda saklanan ile gönderilen mesajları sayar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_20_Compaction;

internal static class TripConversation
{
    public const string Instructions = "İnsanlara gezi planlamada yardım et. İki ya da üç kısa cümleyle cevap ver.";

    // Önemli bilgiler ilk mesajdadır: tekerlekli sandalye ve bütçe.
    private readonly static string[] FirstQuestions =
    [
        "Merhaba! Babamla Lizbon'da dört gün geçireceğiz. Babam tekerlekli sandalye kullanıyor. Bütçemiz 480 euro.",
        "Perşembe 14:00'te iniyoruz. Şehre nasıl gidelim?",
        "İlk akşam ne yiyelim?",
        "Yağmurlu bir gün için hangi müze iyi olur?",
        "Kız kardeşime ne alalım?"
    ];

    public async static Task<ConversationResult> RunAsync(
        AIAgent agent, RecordingChatClient recorder, string lastQuestion, CancellationToken cancellationToken)
    {
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        List<Turn> turns = [];
        string answer = "";

        foreach (string question in FirstQuestions.Append(lastQuestion))
        {
            AgentResponse response = await agent.RunAsync(question, session, cancellationToken: cancellationToken);
            answer = response.Text;

            // Saklanan: session'daki geçmiş. Gönderilen: modele ulaşan liste.
            int stored = session.TryGetInMemoryChatHistory(out List<ChatMessage>? history) ? history.Count : 0;
            turns.Add(new Turn(turns.Count + 1, stored, recorder.LastSentMessages.Count, response.Usage?.InputTokenCount));
        }

        return new ConversationResult(answer, turns, [.. recorder.LastSentMessages.Select(message => $"{message.Role}: {message.Text}")]);
    }
}

public record ConversationResult(string Answer, IReadOnlyList<Turn> Turns, IReadOnlyList<string> SentInLastTurn);

public record Turn(int Number, int StoredMessages, int SentMessages, long? InputTokens);

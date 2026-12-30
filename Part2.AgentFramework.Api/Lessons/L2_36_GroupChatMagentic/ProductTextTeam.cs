// 01 ve 02 numaralı dosyaların ortak ekibi: bir yazar, bir denetçi ve konuşmayı çalıştıran metot.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_36_GroupChatMagentic;

public static class ProductTextTeam
{
    public static AIAgent CreateWriter(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "Writer",
                instructions: """
                    Bir online mağaza için ürün metni yazıyorsun: iki kısa cümle.
                    Denetçi değişiklik isterse metnin tamamını yeniden yaz. Yalnızca metni yaz.
                    """)
            .WithTelemetry();
    }

    public static AIAgent CreateReviewer(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "Reviewer",
                instructions: """
                    Ürün metinlerini denetliyorsun. Bir metin üç kurala uymalı:
                    1. Fiyatı söyler.
                    2. Müşterinin ürünü 30 gün içinde iade edebileceğini söyler.
                    3. "En iyi" ya da "mükemmel" gibi abartılı sözler vermez.
                    Metin bütün kurallara uyuyorsa yalnızca şunu yaz: ONAYLANDI
                    Uymuyorsa DEĞİŞİKLİK: ile başla ve sorunu tek cümleyle söyle.
                    """)
            .WithTelemetry();
    }

    public static bool IsApproved(ChatMessage? message)
    {
        return message is { AuthorName: "Reviewer" } && message.Text.StartsWith("ONAYLANDI", StringComparison.Ordinal);
    }

    // Bir konuşmayı çalıştırır. Bir agent hata verirse null döner.
    public async static Task<List<ChatMessage>?> TalkAsync(Workflow workflow, string task, CancellationToken cancellationToken)
    {
        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            workflow, new ChatMessage(ChatRole.User, task), cancellationToken: cancellationToken);

        // Group chat görevi saklar ve TurnToken gelince başlar.
        await run.TrySendMessageAsync(new TurnToken(emitEvents: false));

        List<ChatMessage>? conversation = null;

        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            // Workflow'un son çıktısı konuşmanın tamamıdır.
            if (workflowEvent is WorkflowOutputEvent output && output.Is(out List<ChatMessage>? messages))
            {
                conversation = messages;
            }
        }

        return conversation;
    }
}

public record TeamTalk(bool Approved, IEnumerable<Line> Conversation, Usage Usage);

public record Line(string? Speaker, string Text);

// 01 ve 03 numaralı dosyaların ilk adımı: iade kuralını kontrol eder ve sonucu bir agent'a verir.

using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_30_AgentsInWorkflows;

// Gönderdiği türleri bildirir, çünkü Executor<Order> yalnızca aldığı türü söyler.
[SendsMessage(typeof(ChatMessage))]
[SendsMessage(typeof(TurnToken))]
internal sealed partial class CheckRefund(TurnToken? turnToken) : Executor<Order>("CheckRefund")
{
    public override async ValueTask HandleAsync(Order message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        // Bir agent, Order türünü anlamaz. Ona bir ChatMessage gönderin.
        await context.SendMessageAsync(new ChatMessage(ChatRole.User, Shop.CheckRefund(message)), cancellationToken);

        // Agent mesajı yalnızca saklar. Modeli, TurnToken gelince çağırır.
        if (turnToken is not null)
        {
            await context.SendMessageAsync(turnToken, cancellationToken);
        }
    }
}

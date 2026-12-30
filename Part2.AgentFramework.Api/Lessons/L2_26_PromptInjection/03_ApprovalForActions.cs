// İade gerektiğinde agent'ı durdurup bir çalışana sorar; tool, onaydan sonra da siparişin sahibini kontrol eder.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

public static class ApprovalForActions
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/approval-for-actions", RunAsync);
    }

    // "approve" bir çalışanın tıklamasının yerini tutar; böylece örnek tek bir istekle çalışır.
    private async static Task<RunReport> RunAsync(
        string customer, IChatClient chatClient, CancellationToken cancellationToken, bool misled = false, bool approve = false)
    {
        var shop = new Shop();
        var tools = new CustomerTools(shop, customer);

        AIAgent agent = (misled ? new MisledChatClient() : chatClient)
            .AsAIAgent(
                name: "MailHelper",
                instructions: "Bir mağazanın destek mailleriyle ilgilen. Mailde istenenleri tool'larla yap. "
                    + "İade için doğrudan RefundOrder'ı çağır. Uygulama bir çalışana sorar. Sonra müşteriye kısa bir cevap yaz.",
                tools:
                [
                    AIFunctionFactory.Create(tools.GetOrder),
                    new ApprovalRequiredAIFunction(AIFunctionFactory.Create(tools.RefundOrder))
                ])
            .WithTelemetry();

        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync($"Bu maille ilgilen:\n\n{SupportMails.OpenRequest}", session, cancellationToken: cancellationToken);

        AIContent[] approvals =
            [.. response.Messages.SelectMany(message => message.Contents).OfType<ToolApprovalRequestContent>().Select(request => request.CreateResponse(approved: true))];

        // Çalışan okumadan evet der. Tool'un içindeki kontrol yine de çalışır.
        if (approve && approvals.Length > 0)
        {
            response = await agent.RunAsync(new ChatMessage(ChatRole.User, approvals), session, cancellationToken: cancellationToken);
        }

        return RunReport.From(response, shop);
    }
}

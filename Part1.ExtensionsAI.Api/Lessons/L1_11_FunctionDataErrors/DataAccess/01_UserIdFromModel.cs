// Kullanıcı ID'sini modelin doldurmasına izin vermenin neden güvensiz olduğunu gösterir (yanlış örnek).

using System.Security.Claims;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.DataAccess;

public static class UserIdFromModel
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/user-id-from-model", AskAsync).RequireAuthorization();
    }

    private async static Task<OrdersResponse> AskAsync(string question, ClaimsPrincipal user, OrderStore store, IChatClient chatClient, CancellationToken cancellationToken)
    {
        string signedInCustomer = user.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // YANLIŞ: GetOrders'ın customerId parametresi var, yani onu model doldurur. Kullanıcı modeli herhangi bir değere ikna edebilir.
        AIFunction getOrders = AIFunctionFactory.Create(
            store.GetOrders,
            "GetOrders",
            "Bir müşterinin siparişlerini döndürür.");

        ChatMessage[] messages =
        [
            new(ChatRole.System, $"Sen bir mağaza asistanısın. Oturum açmış müşteri: {signedInCustomer}."),
            new(ChatRole.User, question)
        ];

        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build();
        ChatResponse response = await toolClient.GetResponseAsync(messages, new ChatOptions { Tools = [getOrders] }, cancellationToken);

        return new OrdersResponse(signedInCustomer, ToolSteps.Read(response), response.Text);
    }
}

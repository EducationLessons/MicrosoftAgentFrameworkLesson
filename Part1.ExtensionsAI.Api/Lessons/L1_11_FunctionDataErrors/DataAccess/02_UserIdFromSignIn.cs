// Kullanıcı ID'sini modelden değil oturum bilgisinden alarak tool'u güvenli hâle getirir (doğru örnek).

using System.Security.Claims;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.DataAccess;

public static class UserIdFromSignIn
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/user-id-from-sign-in", AskAsync).RequireAuthorization();
    }

    private async static Task<OrdersResponse> AskAsync(string question, ClaimsPrincipal user, OrderStore store, IChatClient chatClient, CancellationToken cancellationToken)
    {
        string signedInCustomer = user.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // DOĞRU: lambda'nın parametresi yok. Yukarıdaki, oturum cookie'sinden gelen değişkeni kullanır.
        AIFunction getMyOrders = AIFunctionFactory.Create(
            () => store.GetOrders(signedInCustomer),
            "GetMyOrders",
            "Oturum açmış müşterinin siparişlerini döndürür. Diğer müşterilerin siparişlerine erişilemez.");

        ChatMessage[] messages =
        [
            new(ChatRole.System, "Sen bir mağaza asistanısın."),
            new(ChatRole.User, question)
        ];

        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build();
        ChatResponse response = await toolClient.GetResponseAsync(messages, new ChatOptions { Tools = [getMyOrders] }, cancellationToken);

        return new OrdersResponse(signedInCustomer, ToolSteps.Read(response), response.Text);
    }
}

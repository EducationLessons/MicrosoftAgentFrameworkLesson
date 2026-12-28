using System.Security.Claims;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class UserIdFromSignIn
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/user-id-from-sign-in", AskAsync).RequireAuthorization();
    }

    private static async Task<OrdersResponse> AskAsync(string question, ClaimsPrincipal user, OrderStore store, IChatClient chatClient, CancellationToken cancellationToken)
    {
        string signedInCustomer = user.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // RIGHT: the lambda has no parameter. It uses the variable above, which comes from the sign-in cookie.
        AIFunction getMyOrders = AIFunctionFactory.Create(
            () => store.GetOrders(signedInCustomer),
            "GetMyOrders",
            "Returns the orders of the signed-in customer. Orders of other customers are not available.");

        ChatMessage[] messages =
        [
            new(ChatRole.System, "You are a shop assistant."),
            new(ChatRole.User, question)
        ];

        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build();
        ChatResponse response = await toolClient.GetResponseAsync(messages, new ChatOptions { Tools = [getMyOrders] }, cancellationToken);

        return new OrdersResponse(signedInCustomer, ToolSteps.Read(response), response.Text);
    }
}

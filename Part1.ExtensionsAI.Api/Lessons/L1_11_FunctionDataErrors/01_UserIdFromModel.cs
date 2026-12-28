using System.Security.Claims;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class UserIdFromModel
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/user-id-from-model", AskAsync).RequireAuthorization();
    }

    private static async Task<OrdersResponse> AskAsync(string question, ClaimsPrincipal user, OrderStore store, IChatClient chatClient, CancellationToken cancellationToken)
    {
        string signedInCustomer = user.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // WRONG: GetOrders has a customerId parameter, so the model fills it in. The user can talk it into any value.
        AIFunction getOrders = AIFunctionFactory.Create(
            store.GetOrders,
            "GetOrders",
            "Returns the orders of a customer.");

        ChatMessage[] messages =
        [
            new(ChatRole.System, $"You are a shop assistant. The signed-in customer is {signedInCustomer}."),
            new(ChatRole.User, question)
        ];

        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build();
        ChatResponse response = await toolClient.GetResponseAsync(messages, new ChatOptions { Tools = [getOrders] }, cancellationToken);

        return new OrdersResponse(signedInCustomer, ToolSteps.Read(response), response.Text);
    }
}

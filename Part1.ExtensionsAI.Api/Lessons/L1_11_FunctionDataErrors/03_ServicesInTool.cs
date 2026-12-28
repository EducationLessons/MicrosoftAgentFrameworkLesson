using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class ServicesInTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/services-in-tool", AskAsync).RequireAuthorization();
    }

    private static async Task<ServicesInToolResponse> AskAsync(string question, IServiceProvider requestServices, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIFunction findMyOrder = AIFunctionFactory.Create(FindMyOrder);

        // Build(requestServices) decides which services the tool receives: those of this HTTP request.
        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build(requestServices);
        ChatResponse response = await toolClient.GetResponseAsync(question, new ChatOptions { Tools = [findMyOrder] }, cancellationToken);

        return new ServicesInToolResponse(findMyOrder.JsonSchema, ToolSteps.Read(response), response.Text);
    }

    // The model fills in orderNumber. The library fills in services, and the model never sees that parameter.
    [Description("Finds one order of the signed-in customer. Returns null when the customer has no such order.")]
    private static Order? FindMyOrder([Description("The order number, for example 1001")] int orderNumber, IServiceProvider services)
    {
        var customer = services.GetRequiredService<CurrentCustomer>();
        var store = services.GetRequiredService<OrderStore>();

        // The model chose the order number, so search only in the orders of this customer.
        return store.GetOrders(customer.Id).FirstOrDefault(order => order.Number == orderNumber);
    }
}

public record ServicesInToolResponse(object ToolSchema, string[] ToolSteps, string Answer);

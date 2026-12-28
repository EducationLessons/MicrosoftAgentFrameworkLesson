using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;

public static class OrderMatters
{
    private const string LoggingOutsideKey = "logging-outside";
    private const string LoggingInsideKey = "logging-inside";

    // The same two pieces in a different order. The first Use call is the outermost layer.
    public static void AddClients(IServiceCollection services)
    {
        services.AddKeyedChatClient(LoggingOutsideKey, provider => provider.GetRequiredService<IChatClient>())
            .UseLogging()
            .UseFunctionInvocation();

        services.AddKeyedChatClient(LoggingInsideKey, provider => provider.GetRequiredService<IChatClient>())
            .UseFunctionInvocation()
            .UseLogging();
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/logging-outside", ([FromKeyedServices(LoggingOutsideKey)] IChatClient chatClient, CancellationToken cancellationToken) =>
            AskAsync(chatClient, cancellationToken));
        lesson.MapGet("/logging-inside", ([FromKeyedServices(LoggingInsideKey)] IChatClient chatClient, CancellationToken cancellationToken) =>
            AskAsync(chatClient, cancellationToken));
    }

    private static async Task<OrderMattersResponse> AskAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(GetOrderStatus)] };

        ChatResponse response = await chatClient.GetResponseAsync("Where is my order 1042?", options, cancellationToken);

        return new OrderMattersResponse(response.Text);
    }

    [Description("Returns the status of an order.")]
    private static string GetOrderStatus(int orderNumber)
    {
        return $"Order {orderNumber} was shipped yesterday.";
    }
}

public record OrderMattersResponse(string Answer);

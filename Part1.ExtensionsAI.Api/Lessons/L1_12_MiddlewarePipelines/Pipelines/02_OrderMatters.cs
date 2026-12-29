// Aynı iki middleware'in sırası değişince log'a yazılanların nasıl değiştiğini gösterir.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.Pipelines;

public static class OrderMatters
{
    private const string LoggingOutsideKey = "logging-outside";
    private const string LoggingInsideKey = "logging-inside";

    // Aynı iki parça, farklı sırada. İlk Use çağrısı en dış katmandır.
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

    private async static Task<OrderMattersResponse> AskAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(GetOrderStatus)] };

        ChatResponse response = await chatClient.GetResponseAsync("1042 numaralı siparişim nerede?", options, cancellationToken);

        return new OrderMattersResponse(response.Text);
    }

    [Description("Bir siparişin durumunu döndürür.")]
    private static string GetOrderStatus(int orderNumber)
    {
        return $"{orderNumber} numaralı sipariş dün kargoya verildi.";
    }
}

public record OrderMattersResponse(string Answer);

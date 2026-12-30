// Aynı soruyu, aynı modeli ve aynı MCP sunucusunu iki yolla kullanır: çağrıyı sağlayıcı yapar ya da bizim uygulamamız yapar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_11_HostedMcpTools;

public static class WhoCallsTheServer
{
    private const string Instructions = "Önce Microsoft dokümantasyonunda ara, sonra tek bir kısa cümleyle cevapla.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/who-calls-the-server", AskBothAsync);
    }

    private async static Task<WhoCallsTheServerResponse> AskBothAsync(
        string question, [FromKeyedServices(HostedMcpChatClient.Key)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // 1. Sağlayıcı çağırır. Yalnızca adresi veririz.
        AIAgent hostedAgent = chatClient
            .AsAIAgent(name: "HostedAgent", instructions: Instructions, tools: [LearnMcpServer.CreateHostedTool(LearnMcpServer.Address)])
            .WithTelemetry();

        AgentResponse hosted = await hostedAgent.RunAsync(question, cancellationToken: cancellationToken);

        // 2. Uygulamamız çağırır. Bağlantıyı biz açarız ve agent, tool'ları bu süreçte çalıştırır.
        var transport = new HttpClientTransport(new HttpClientTransportOptions { Endpoint = LearnMcpServer.Address });
        await using McpClient mcpClient = await McpClient.CreateAsync(transport, cancellationToken: cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        AIAgent localAgent = chatClient
            .AsAIAgent(name: "LocalAgent", instructions: Instructions, tools: [.. tools])
            .WithTelemetry();

        AgentResponse local = await localAgent.RunAsync(question, cancellationToken: cancellationToken);

        return new WhoCallsTheServerResponse(CallCounts.From(hosted), CallCounts.From(local));
    }
}

public record WhoCallsTheServerResponse(CallCounts Hosted, CallCounts Local);

// Hosted çağrılar McpServerToolCallContent olarak, uygulamamızın çalıştırdıkları FunctionCallContent olarak görünür.
public record CallCounts(string Answer, int CallsByProvider, int CallsByOurApp)
{
    public static CallCounts From(AgentResponse response)
    {
        List<AIContent> contents = [.. response.Messages.SelectMany(message => message.Contents)];

        return new CallCounts(
            response.Text,
            contents.OfType<McpServerToolCallContent>().Count(),
            contents.OfType<FunctionCallContent>().Count());
    }
}

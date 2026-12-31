// Sunucunun prompt'larını listeler, birini argümanlarıyla alır ve agent'ı onunla çalıştırır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_43_McpBeyondTools;

public static class UsePrompt
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/use-prompt", RunAsync);
    }

    private async static Task<UsePromptResponse> RunAsync(string topic, int people, BookingMcpServer server, IChatClient chatClient, CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);

        // Her prompt'un bir adı, açıklaması ve argüman listesi vardır.
        IList<McpClientPrompt> prompts = await mcpClient.ListPromptsAsync(cancellationToken: cancellationToken);

        // Sunucu, argümanları metne yerleştirir ve hazır mesajları döndürür. Model burada çağrılmaz.
        GetPromptResult prompt = await mcpClient.GetPromptAsync(
            "plan_meeting",
            new Dictionary<string, object?> { ["topic"] = topic, ["people"] = people },
            cancellationToken: cancellationToken);

        // ToChatMessages, MCP mesajlarını agent'ın anladığı ChatMessage türüne çevirir.
        IList<ChatMessage> messages = prompt.ToChatMessages();

        AIAgent agent = chatClient
            .AsAIAgent(name: "RoomAssistant", instructions: "Toplantı odaları konusunda yardım eden bir asistansın.")
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(messages, cancellationToken: cancellationToken);

        return new UsePromptResponse(
            [.. prompts.Select(item => $"{item.Name}({string.Join(", ", item.ProtocolPrompt.Arguments?.Select(argument => argument.Name) ?? [])})")],
            messages[0].Text,
            response.Text);
    }
}

public record UsePromptResponse(string[] Prompts, string PromptText, string Answer);

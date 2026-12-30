// Agent'ı OpenAI'ın Chat Completions protokolüyle açar. Sunucu konuşmayı saklamaz.

using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_04_OpenAICompatibleEndpoints;

public static class ChatCompletions
{
    public static void Register(WebApplicationBuilder builder)
    {
        builder.AddOpenAIChatCompletions();
    }

    public static void Map(WebApplication app)
    {
        // Filtre olmadan ilk "choice" metin değil, sunucunun çoktan çalıştırdığı tool çağrısı olur.
        AIAgent agent = app.Services.GetRequiredKeyedService<AIAgent>(MuseumGuide.AgentName)
            .AsBuilder()
            .Use(runFunc: KeepTextAsync, runStreamingFunc: KeepTextStreamingAsync)
            .Build();

        app.MapOpenAIChatCompletions(agent, $"{MuseumGuide.BasePath}/chat/completions");
    }

    private async static Task<AgentResponse> KeepTextAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, CancellationToken cancellationToken)
    {
        AgentResponse response = await innerAgent.RunAsync(messages, session, options, cancellationToken);
        response.Messages = [new ChatMessage(ChatRole.Assistant, response.Text)];

        return response;
    }

    private async static IAsyncEnumerable<AgentResponseUpdate> KeepTextStreamingAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (AgentResponseUpdate update in innerAgent.RunStreamingAsync(messages, session, options, cancellationToken))
        {
            // Boş metinler de tool çağrısının parçasıdır. UsageContent token sayılarını taşır.
            update.Contents = [.. update.Contents.Where(content => content is TextContent { Text.Length: > 0 } or UsageContent)];
            yield return update;
        }
    }
}

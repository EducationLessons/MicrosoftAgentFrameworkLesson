// Her cevabın sonuna bir not ekler; hem normal hem streaming çağrılarda.

using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.ResultOverrides;

public static class AddNotice
{
    private const string Notice = "Bu cevabı yapay zekâ yazdı.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/add-notice", AskAsync);
        lesson.MapGet("/add-notice-streaming", StreamAsync);
    }

    private async static Task<AddNoticeResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AgentResponse response = await CreateAgent(chatClient).RunAsync(question, cancellationToken: cancellationToken);

        return new AddNoticeResponse(response.Text, response.Usage?.TotalTokenCount);
    }

    private static IResult StreamAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        return Results.ServerSentEvents(CreateAgent(chatClient)
            .RunStreamingAsync(question, cancellationToken: cancellationToken)
            .Where(update => update.Text.Length > 0)
            .Select(update => update.Text));
    }

    private static AIAgent CreateAgent(IChatClient chatClient)
    {
        return ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: AddAsync, runStreamingFunc: AddStreamingAsync)
            .Build()
            .WithTelemetry();
    }

    private async static Task<AgentResponse> AddAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, CancellationToken cancellationToken)
    {
        AgentResponse response = await innerAgent.RunAsync(messages, session, options, cancellationToken);

        // Bir mesajı fazla olan yeni bir liste. Kullanım bilgisi, tool çağrıları ve asıl mesajlar olduğu gibi kalır.
        response.Messages = [.. response.Messages, new ChatMessage(ChatRole.Assistant, Notice)];
        return response;
    }

    private async static IAsyncEnumerable<AgentResponseUpdate> AddStreamingAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (AgentResponseUpdate update in innerAgent.RunStreamingAsync(messages, session, options, cancellationToken))
        {
            yield return update;
        }

        // Kendi ID'si, notu ayrı bir mesaj yapar.
        yield return new AgentResponseUpdate(ChatRole.Assistant, Notice) { MessageId = Guid.NewGuid().ToString("N") };
    }
}

public record AddNoticeResponse(string Answer, long? TotalTokens);

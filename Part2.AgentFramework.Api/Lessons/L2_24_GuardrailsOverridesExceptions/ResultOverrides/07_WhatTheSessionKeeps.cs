// Aynı değişikliğin agent katmanında ve chat client katmanında session'a etkisini karşılaştırır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.ResultOverrides;

public static class WhatTheSessionKeeps
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/what-the-session-keeps", CompareAsync);
    }

    private async static Task<SessionComparison> CompareAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Agent katmanı: bu kod cevabı değiştirdiğinde agent onu çoktan kaydetmiştir.
        AIAgent maskInAgent = ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: async (messages, session, options, innerAgent, token) =>
            {
                AgentResponse response = await innerAgent.RunAsync(messages, session, options, token);
                response.Messages = PhoneMask.Mask(response.Messages);
                return response;
            }, runStreamingFunc: null)
            .Build()
            .WithTelemetry();

        // Chat client katmanı: değişiklik, agent cevabı kaydetmeden önce olur.
        IChatClient maskingClient = chatClient.AsBuilder()
            .Use(getResponseFunc: async (messages, options, innerClient, token) =>
            {
                ChatResponse response = await innerClient.GetResponseAsync(messages, options, token);
                response.Messages = PhoneMask.Mask(response.Messages);
                return response;
            }, getStreamingResponseFunc: null)
            .Build();
        AIAgent maskInChatClient = ParcelAgent.Create(maskingClient).WithTelemetry();

        return new SessionComparison(
            await RunAsync(maskInAgent, question, cancellationToken),
            await RunAsync(maskInChatClient, question, cancellationToken));
    }

    private async static Task<AnswerAndSession> RunAsync(AIAgent agent, string question, CancellationToken cancellationToken)
    {
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(question, session, cancellationToken: cancellationToken);

        session.TryGetInMemoryChatHistory(out List<ChatMessage>? history);
        return new AnswerAndSession(response.Text, history?[^1].Text);
    }
}

public record SessionComparison(AnswerAndSession AgentLayer, AnswerAndSession ChatClientLayer);

public record AnswerAndSession(string CallerGets, string? SessionKeeps);

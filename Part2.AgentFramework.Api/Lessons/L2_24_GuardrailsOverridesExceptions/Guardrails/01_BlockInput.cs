// Kart numarası içeren bir mesajı, model çağrılmadan önce durdurur.

using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Guardrails;

public static partial class BlockInput
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/block-input", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: CheckInputAsync, runStreamingFunc: null)
            .Build()
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new BlockInputResponse(response.Text, Blocked: response.FinishReason == ChatFinishReason.ContentFilter));
    }

    private async static Task<AgentResponse> CheckInputAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, CancellationToken cancellationToken)
    {
        ChatMessage[] input = [.. messages];

        if (input.Any(message => CardNumber().IsMatch(message.Text)))
        {
            // innerAgent çağrılmaz, bu yüzden modele hiçbir şey gönderilmez.
            return new AgentResponse(new ChatMessage(ChatRole.Assistant, "Lütfen bu sohbette kart numarası göndermeyin."))
            {
                FinishReason = ChatFinishReason.ContentFilter
            };
        }

        return await innerAgent.RunAsync(input, session, options, cancellationToken);
    }

    // 13 ile 19 arası rakam; aralarında boşluk ya da tire olabilir.
    [GeneratedRegex(@"\b\d(?:[ -]?\d){12,18}\b")]
    private static partial Regex CardNumber();
}

public record BlockInputResponse(string Answer, bool Blocked);

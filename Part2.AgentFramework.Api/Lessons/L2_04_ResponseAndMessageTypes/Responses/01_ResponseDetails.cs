// AgentResponse'un metin dışında taşıdığı bilgileri (bitiş nedeni, token'lar, ID'ler) gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes.Responses;

public static class ResponseDetails
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/response-details", RunAsync);
    }

    private async static Task<IResult> RunAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = chatClient
            .AsAIAgent(name: "Helper", instructions: "Tek bir kısa cümleyle cevap ver.")
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Text cevaptır. Diğer property'ler çalıştırmayı tanımlar ve her biri null olabilir.
        return Results.Ok(new ResponseDetailsResult(
            response.Text,
            response.FinishReason?.Value,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount,
            response.Usage?.ReasoningTokenCount,
            response.ResponseId,
            response.AgentId,
            response.CreatedAt));
    }
}

public record ResponseDetailsResult(
    string Text,
    string? FinishReason,
    long? InputTokens,
    long? OutputTokens,
    long? ReasoningTokens,
    string? ResponseId,
    string? AgentId,
    DateTimeOffset? CreatedAt);

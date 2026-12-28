using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes;

public static class ResponseDetails
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/response-details", RunAsync);
    }

    private static async Task<IResult> RunAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = chatClient
            .AsAIAgent(name: "Helper", instructions: "Answer in one short sentence.")
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Text is the answer. The other properties describe the run, and each of them can be null.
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

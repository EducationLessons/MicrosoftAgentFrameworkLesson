// Modelin gördüğü tool sonucunu değiştirir; böylece model telefon numarasını hiç öğrenmez.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.ResultOverrides;

public static class ChangeToolResult
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/change-tool-result", AskAsync);
    }

    private async static Task<ChangeToolResultResponse> AskAsync(string question, ToolResultMask mask, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = ParcelAgent.Create(chatClient)
            .AsBuilder()
            .Use((_, context, next, token) => mask.MaskAsync(context, next, token))
            .Build()
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        IEnumerable<string?> results = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionResultContent>()
            .Select(content => content.Result?.ToString());

        return new ChangeToolResultResponse(response.Text, [.. results]);
    }
}

public record ChangeToolResultResponse(string Answer, string?[] ToolResultsSentToModel);

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class ToolChoice
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/tool-choice", AskAsync);
    }

    private static async Task<IResult> AskAsync(string question, string mode, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatToolMode? toolMode = mode switch
        {
            "auto" => ChatToolMode.Auto, // The model decides. This is the default.
            "none" => ChatToolMode.None, // The model sees the tools but must not ask for one.
            "require-any" => ChatToolMode.RequireAny, // The model must ask for at least one tool.
            "require-pay-date" => ChatToolMode.RequireSpecific("GetNextPayDate"), // The model must ask for this one.
            _ => null
        };

        if (toolMode is null)
        {
            return Results.Problem($"Mode '{mode}' does not exist.", statusCode: StatusCodes.Status400BadRequest);
        }

        var options = new ChatOptions { Tools = [.. HrTools.All], ToolMode = toolMode };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new ToolChoiceResponse(response.Text, ToolRounds.Read(response)));
    }
}

public record ToolChoiceResponse(string Answer, string[] ToolRounds);

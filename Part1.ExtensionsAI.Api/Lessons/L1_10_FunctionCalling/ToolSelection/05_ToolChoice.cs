// ChatToolMode ile modelin tool kullanımını serbest bırakır, yasaklar ya da zorunlu kılar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.ToolSelection;

public static class ToolChoice
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/tool-choice", AskAsync);
    }

    private async static Task<IResult> AskAsync(string question, string mode, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatToolMode? toolMode = mode switch
        {
            "auto" => ChatToolMode.Auto, // Kararı model verir. Varsayılan budur.
            "none" => ChatToolMode.None, // Model tool'ları görür ama hiçbirini isteyemez.
            "require-any" => ChatToolMode.RequireAny, // Model en az bir tool istemek zorundadır.
            "require-pay-date" => ChatToolMode.RequireSpecific("GetNextPayDate"), // Model bu tool'u istemek zorundadır.
            _ => null
        };

        if (toolMode is null)
        {
            return Results.Problem($"'{mode}' modu yok.", statusCode: StatusCodes.Status400BadRequest);
        }

        var options = new ChatOptions { Tools = [.. HrTools.All], ToolMode = toolMode };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new ToolChoiceResponse(response.Text, ToolRounds.Read(response)));
    }
}

public record ToolChoiceResponse(string Answer, string[] ToolRounds);

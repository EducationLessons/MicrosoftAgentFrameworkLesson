using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;

public static class ModelPerRequest
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/model-per-request", AskAsync);
    }

    private static async Task<IResult> AskAsync(string question, string model, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Callers may only choose from our list. Otherwise they could pick a very expensive model.
        if (!VendorModels.All.Contains(model))
        {
            return Results.Problem($"Model '{model}' is not allowed.", statusCode: StatusCodes.Status400BadRequest);
        }

        // ModelId replaces the configured model for this one call.
        var options = new ChatOptions { ModelId = model };
        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new ModelPerRequestResponse(response.ModelId, response.Text));
    }
}

public record ModelPerRequestResponse(string? Model, string Answer);

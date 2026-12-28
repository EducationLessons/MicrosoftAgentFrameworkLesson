using System.ClientModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;

public static class FallbackModel
{
    // The first model does not exist, so its call always fails and the second one has to answer.
    private static readonly string[] ModelsInOrder = ["openai/this-model-does-not-exist", "mistralai/mistral-5-flash"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/fallback-model", AskAsync);
    }

    private static async Task<IResult> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var failures = new List<string>();

        foreach (string model in ModelsInOrder)
        {
            try
            {
                var options = new ChatOptions { ModelId = model };
                ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

                return Results.Ok(new FallbackModelResponse(response.ModelId, response.Text, failures));
            }
            catch (ClientResultException exception)
            {
                // The service answered with an error. Remember it and try the next model.
                failures.Add($"{model}: HTTP {exception.Status}");
            }
        }

        return Results.Problem("No model could answer.", statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}

public record FallbackModelResponse(string? Model, string Answer, List<string> Failures);

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;

public static class ModelFromConfiguration
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/model-from-configuration", AskAsync);
    }

    private static async Task<ModelFromConfigurationResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // No model name here. The setting OpenRouter:Model decides which model answers.
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new ModelFromConfigurationResponse(response.ModelId, response.Text);
    }
}

public record ModelFromConfigurationResponse(string? Model, string Answer);

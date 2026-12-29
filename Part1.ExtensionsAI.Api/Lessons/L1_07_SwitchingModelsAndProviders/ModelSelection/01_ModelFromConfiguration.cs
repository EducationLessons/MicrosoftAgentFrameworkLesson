// Modeli koddan değil yapılandırmadan seçer, böylece model kod değişmeden değiştirilebilir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders.ModelSelection;

public static class ModelFromConfiguration
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/model-from-configuration", AskAsync);
    }

    private async static Task<ModelFromConfigurationResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Burada model adı yok. Hangi modelin cevap vereceğini OpenRouter:Model ayarı belirler.
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new ModelFromConfigurationResponse(response.ModelId, response.Text);
    }
}

public record ModelFromConfigurationResponse(string? Model, string Answer);

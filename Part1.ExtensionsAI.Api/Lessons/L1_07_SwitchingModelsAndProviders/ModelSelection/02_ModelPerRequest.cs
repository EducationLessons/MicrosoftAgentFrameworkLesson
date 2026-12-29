// Çağıranın, izin verilen listeden her istek için farklı bir model seçmesini sağlar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders.ModelSelection;

public static class ModelPerRequest
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/model-per-request", AskAsync);
    }

    private async static Task<IResult> AskAsync(string question, string model, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Çağıranlar yalnızca bizim listemizden seçebilir. Aksi hâlde çok pahalı bir model seçebilirler.
        if (!VendorModels.All.Contains(model))
        {
            return Results.Problem($"'{model}' modeline izin verilmiyor.", statusCode: StatusCodes.Status400BadRequest);
        }

        // ModelId, yalnızca bu çağrı için yapılandırılmış modelin yerine geçer.
        var options = new ChatOptions { ModelId = model };
        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new ModelPerRequestResponse(response.ModelId, response.Text));
    }
}

public record ModelPerRequestResponse(string? Model, string Answer);

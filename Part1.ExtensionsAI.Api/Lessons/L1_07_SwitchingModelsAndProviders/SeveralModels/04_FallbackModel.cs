// Bir model hata verdiğinde soruyu sıradaki yedek modele gönderir.

using System.ClientModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders.SeveralModels;

public static class FallbackModel
{
    // İlk model mevcut değildir; bu yüzden çağrısı hep başarısız olur ve ikincisi cevap vermek zorunda kalır.
    private readonly static string[] ModelsInOrder = ["openai/this-model-does-not-exist", "mistralai/mistral-5-flash"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/fallback-model", AskAsync);
    }

    private async static Task<IResult> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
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
                // Servis hatayla cevap verdi. Hatayı sakla ve sonraki modeli dene.
                failures.Add($"{model}: HTTP {exception.Status}");
            }
        }

        return Results.Problem("Hiçbir model cevap veremedi.", statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}

public record FallbackModelResponse(string? Model, string Answer, List<string> Failures);

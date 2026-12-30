// Bir metinden (prompt) tek bir görsel üretir ve görseli dosya olarak döndürür.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_27_ImageGeneration;

public static class GenerateAnImage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/generate-an-image", GenerateAsync);
    }

    private async static Task<IResult> GenerateAsync(string? prompt, IImageGenerator imageGenerator, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return Results.Problem("'prompt' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // PNG isteriz. Böylece gelen byte'lar, cevabın bildirdiği media type ile aynı olur.
        var options = new ImageGenerationOptions { MediaType = "image/png" };

        // Model bitirene kadar bekler. Cevap metin değil, görselin byte'larıdır.
        ImageGenerationResponse response = await imageGenerator.GenerateImagesAsync(prompt, options, cancellationToken);

        DataContent image = response.Contents.OfType<DataContent>().First();

        return Results.File(image.Data.ToArray(), image.MediaType);
    }
}

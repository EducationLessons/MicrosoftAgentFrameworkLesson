// ImageGenerationOptions ile görselin boyutunu ve dosya biçimini seçer.

using System.Drawing;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_27_ImageGeneration;

public static class SizeAndFormat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/size-and-format", GenerateAsync);
    }

    private async static Task<IResult> GenerateAsync(string? prompt, IImageGenerator imageGenerator, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return Results.Problem("'prompt' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        var options = new ImageGenerationOptions
        {
            // Genişlik ve yükseklik, piksel olarak. FLUX.2 modelleri 16'nın katlarını kabul eder.
            ImageSize = new Size(768, 512),
            // JPEG, fotoğraf gibi görsellerde PNG'den çok daha küçük bir dosya verir.
            MediaType = "image/jpeg"
        };

        ImageGenerationResponse response = await imageGenerator.GenerateImagesAsync(prompt, options, cancellationToken);

        DataContent image = response.Contents.OfType<DataContent>().First();

        // image.MediaType burada "image/png" der, çünkü OpenRouter cevabında biçim alanı yoktur. İstediğimiz biçimi kullanırız.
        return Results.File(image.Data.ToArray(), options.MediaType);
    }
}

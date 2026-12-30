// Görselin byte'ları yerine, görselin indirileceği adresi (URL) ister.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_27_ImageGeneration;

public static class ImageAsUrl
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/image-as-url", GenerateAsync);
    }

    private async static Task<IResult> GenerateAsync(string? prompt, IImageGenerator imageGenerator, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return Results.Problem("'prompt' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Uri: sağlayıcı görseli kendi tarafında saklar ve bize yalnızca adresini verir.
        var options = new ImageGenerationOptions { ResponseFormat = ImageGenerationResponseFormat.Uri };

        ImageGenerationResponse response = await imageGenerator.GenerateImagesAsync(prompt, options, cancellationToken);

        // Bu kez içerik DataContent değil, UriContent'tir.
        UriContent image = response.Contents.OfType<UriContent>().First();

        return Results.Ok(new ImageAsUrlResponse(image.Uri));
    }
}

public record ImageAsUrlResponse(Uri Url);

// Yüklenen bir MP3 dosyasını ISpeechToTextClient ile metne çevirir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_26_Speech;

public static class SpeechToText
{
    public static void Map(RouteGroupBuilder lesson)
    {
        // IFormFile alan endpoint'ler antiforgery token'ı ister. Burada cookie ile giriş yok, bu yüzden kapatılır.
        lesson.MapPost("/speech-to-text", TranscribeAsync).DisableAntiforgery();
    }

    // Ses, multipart/form-data isteğindeki "file" alanından gelir.
    private async static Task<IResult> TranscribeAsync(IFormFile file, ISpeechToTextClient transcriptionClient, CancellationToken cancellationToken)
    {
        if (file.ContentType is not "audio/mpeg")
        {
            return Results.Problem("MP3 biçiminde bir ses dosyası gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // Konuşulan dili söylemek zorunlu değildir, ama modelin dili tahmin etmesine gerek kalmaz.
        var options = new SpeechToTextOptions { SpeechLanguage = "tr" };

        await using Stream audio = file.OpenReadStream();
        SpeechToTextResponse response = await transcriptionClient.GetTextAsync(audio, options, cancellationToken);

        return Results.Ok(new SpeechToTextResult(response.Text, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount));
    }
}

public record SpeechToTextResult(string Text, long? InputTokens, long? OutputTokens);

// Bir metni ITextToSpeechClient ile sese çevirir ve MP3 dosyası olarak döndürür.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_26_Speech;

public static class TextToSpeech
{
    // Ücret karakter sayısına göre hesaplanır, bu yüzden metni kısa tutarız.
    private const int MaxCharacters = 300;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/text-to-speech", SpeakAsync);
    }

    private async static Task<IResult> SpeakAsync(string? text, ITextToSpeechClient speechClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length > MaxCharacters)
        {
            return Results.Problem($"'text' sorgu parametresi zorunludur ve en fazla {MaxCharacters} karakter olabilir.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Ses kimlikleri modele göre değişir. Bu ses, kullandığımız modelin Türkçe seslerinden biridir.
        var options = new TextToSpeechOptions { VoiceId = "tr-TR-Elif:MAI-Voice-2.1-Flash", AudioFormat = "mp3" };

        TextToSpeechResponse response = await speechClient.GetAudioAsync(text, options, cancellationToken);

        // Ses, cevabın içinde DataContent olarak gelir: byte'lar ve media type.
        DataContent audio = response.Contents.OfType<DataContent>().First();

        return Results.File(audio.Data.ToArray(), audio.MediaType, "speech.mp3");
    }
}

// OpenRouter için kendi ISpeechToTextClient uygulamamızı tanımlar.

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_26_Speech;

// ISpeechToTextClient ile OpenRouter'ın transcription API'si arasında çeviri yapar. Yalnızca MP3 gönderir.
public sealed class OpenRouterSpeechToTextClient(HttpClient httpClient, string model) : ISpeechToTextClient
{
    // Trace'te modelin adı görünsün diye. UseOpenTelemetry bunu GetService ile sorar.
    private readonly SpeechToTextClientMetadata _metadata = new("openrouter", httpClient.BaseAddress, model);

    public async Task<SpeechToTextResponse> GetTextAsync(
        Stream audioSpeechStream, SpeechToTextOptions? options = null, CancellationToken cancellationToken = default)
    {
        using var audio = new MemoryStream();
        await audioSpeechStream.CopyToAsync(audio, cancellationToken);

        // OpenRouter, sesi JSON içinde base64 olarak kabul eder.
        var body = new JsonObject
        {
            ["model"] = options?.ModelId ?? model,
            ["input_audio"] = new JsonObject { ["data"] = Convert.ToBase64String(audio.ToArray()), ["format"] = "mp3" }
        };

        if (options?.SpeechLanguage is { } language)
        {
            body["language"] = language;
        }

        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("audio/transcriptions", body, cancellationToken);
        response.EnsureSuccessStatusCode();
        JsonElement json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        JsonElement usage = json.GetProperty("usage");

        return new SpeechToTextResponse(json.GetProperty("text").GetString() ?? string.Empty)
        {
            ModelId = options?.ModelId ?? model,
            Usage = new UsageDetails
            {
                InputTokenCount = usage.GetProperty("input_tokens").GetInt64(),
                OutputTokenCount = usage.GetProperty("output_tokens").GetInt64(),
                TotalTokenCount = usage.GetProperty("total_tokens").GetInt64()
            }
        };
    }

    // Arayüz streaming metodunu da ister. Bu istemci metnin tamamını bekler ve tek parça olarak verir.
    public async IAsyncEnumerable<SpeechToTextResponseUpdate> GetStreamingTextAsync(
        Stream audioSpeechStream, SpeechToTextOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        SpeechToTextResponse response = await GetTextAsync(audioSpeechStream, options, cancellationToken);

        foreach (SpeechToTextResponseUpdate update in response.ToSpeechToTextResponseUpdates())
        {
            yield return update;
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is not null ? null
        : serviceType == typeof(SpeechToTextClientMetadata) ? _metadata
        : serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose()
    {
        // Yapılacak bir şey yok: HttpClient, IHttpClientFactory'ye aittir.
    }
}

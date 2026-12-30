// Ders 1.26 (Konuşmadan metne, metinden konuşmaya): iki ses istemcisini kaydeder, endpoint'leri /1-26 altında toplar.

using System.Net.Http.Headers;
using Microsoft.Extensions.AI;
using OpenAI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_26_Speech;

public static class Lesson
{
    private const string SpeechModel = "microsoft/mai-voice-2.1-flash";
    private const string TranscriptionModel = "openai/gpt-4o-mini-transcribe";
    private const string HttpClientName = "openrouter-transcription";

    public static void AddLesson126(this WebApplicationBuilder builder)
    {
        string? apiKey = builder.Configuration["OpenRouter:ApiKey"];
        string endpoint = builder.Configuration["OpenRouter:Endpoint"]
            ?? throw new InvalidOperationException("OpenRouter:Endpoint eksik.");

        // Metinden konuşmaya: paketin hazır adaptörü OpenRouter ile çalışır.
        builder.Services
            .AddTextToSpeechClient(services =>
                services.GetRequiredService<OpenAIClient>().GetAudioClient(SpeechModel).AsITextToSpeechClient())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);

        // Konuşmadan metne: hazır adaptör OpenRouter'da 400 alır, bu yüzden kendi istemcimizi kaydederiz.
        builder.Services.AddHttpClient(HttpClientName, httpClient =>
        {
            httpClient.BaseAddress = new Uri($"{endpoint}/");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        });

        builder.Services
            .AddSpeechToTextClient(
                services => new OpenRouterSpeechToTextClient(
                    services.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName), TranscriptionModel),
                ServiceLifetime.Transient)
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }

    public static void MapLesson126(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-26");

        TextToSpeech.Map(lesson);
        SpeechToText.Map(lesson);
    }
}

// Yavaş bir kaynağı taklit eden tool'u ve onu kullanan araştırmacı agent'ı tanımlar; iki örnek de bunu kullanır.

using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_44_BackgroundAgents;

// Her istek kendi arşivini oluşturur; saat istekle birlikte başlar.
internal sealed class CityArchive
{
    private readonly static Dictionary<string, string> Facts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Antalya"] = "Mayıs: 26 derece, otel gecelik 95 EUR, İstanbul'dan uçuş 75 dakika, deniz kenarında.",
        ["Bodrum"] = "Mayıs: 24 derece, otel gecelik 120 EUR, İstanbul'dan uçuş 70 dakika, deniz kenarında.",
        ["Trabzon"] = "Mayıs: 17 derece, otel gecelik 60 EUR, İstanbul'dan uçuş 105 dakika, yağmur olasılığı yüksek."
    };

    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly ConcurrentQueue<Lookup> _lookups = new();

    public double ElapsedSeconds => Math.Round(_clock.Elapsed.TotalSeconds, 1);

    public Lookup[] Lookups => [.. _lookups];

    // Araştırmacı: kendi talimatları ve kendi tool'u olan normal bir agent.
    public AIAgent CreateResearcher(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "CityResearcher",
                description: "Tek bir şehrin mayıs ayı bilgilerini seyahat arşivinden getirir. Şehrin adını ister.",
                instructions: "Sorulan şehri arşivde ara. Yalnızca tool'un döndürdüğü bilgileri kullan. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(GetCityFactsAsync)])
            .WithTelemetry();
    }

    [Description("Seyahat arşivinden bir şehrin mayıs ayı bilgilerini getirir. Arşiv yavaştır.")]
    private async Task<string> GetCityFactsAsync([Description("Şehrin adı")] string city, CancellationToken cancellationToken)
    {
        double startedAt = ElapsedSeconds;

        // Yavaş kaynak: her arama 3 saniye sürer.
        await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);

        _lookups.Enqueue(new Lookup(city, startedAt, ElapsedSeconds));

        return Facts.GetValueOrDefault(city, "Bu şehir arşivde yok.");
    }
}

public record Lookup(string City, double StartedAt, double FinishedAt);

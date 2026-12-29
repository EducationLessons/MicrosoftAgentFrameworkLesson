// Bu derste kullanılmasına izin verilen modellerin listesini tutar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;

public static class VendorModels
{
    // Bu API'nin kullanabileceği modeller: her üreticiden bir küçük model.
    public readonly static string[] All =
    [
        "openai/gpt-6-luna",
        "anthropic/claude-haiku-5.5",
        "google/gemini-3.1-flash-lite",
        "mistralai/mistral-5-flash"
    ];
}

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;

public static class VendorModels
{
    // The models this API may use: one small model from each vendor.
    public static readonly string[] All =
    [
        "openai/gpt-6-luna",
        "anthropic/claude-haiku-5.5",
        "google/gemini-3.1-flash-lite",
        "mistralai/mistral-5-flash"
    ];
}

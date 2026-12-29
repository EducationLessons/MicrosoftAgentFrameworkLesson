// Modelin dolduracağı kontrol listesinin ve adımlarının türlerini tanımlar.

using System.ComponentModel;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput.ChecklistSamples;

public record Checklist(IReadOnlyList<ChecklistStep> Steps);

public record ChecklistStep(
    string Title,
    [property: Description("Tek bir kısa cümle.")] string Details,
    [property: Description("Bekleme süresi dahil bu adımın ne kadar sürdüğü.")] int Minutes);

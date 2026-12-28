using System.ComponentModel;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput;

public record Checklist(IReadOnlyList<ChecklistStep> Steps);

public record ChecklistStep(
    string Title,
    [property: Description("One short sentence.")] string Details,
    [property: Description("How long this step takes, including waiting time.")] int Minutes);

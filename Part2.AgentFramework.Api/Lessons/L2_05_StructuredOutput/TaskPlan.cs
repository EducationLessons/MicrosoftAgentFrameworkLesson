using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;

public record TaskPlan(string Title, IReadOnlyList<TaskStep> Steps);

public record TaskStep(
    [property: Description("One short sentence.")] string Description,
    int Minutes);

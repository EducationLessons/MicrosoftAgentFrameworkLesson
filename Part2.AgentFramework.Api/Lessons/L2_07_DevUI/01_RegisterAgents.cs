using System.ComponentModel;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_07_DevUI;

public static class RegisterAgents
{
    private const string TaskOrganizer = "TaskOrganizer";
    public const string DayPlanner = "DayPlanner";

    public static void AddAgents(WebApplicationBuilder builder)
    {
        // DevUI finds agents in the service container, so register them there under their names.
        builder.AddAIAgent(TaskOrganizer, (services, name) => services
            .GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: name,
                description: "Breaks a task into steps.",
                instructions: "Break the user's task into at most five short, numbered steps. Return only the steps.")
            .WithTelemetry());

        builder.AddAIAgent(DayPlanner, (services, name) => services
            .GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: name,
                description: "Plans a day from the task list.",
                instructions: "Look up the user's tasks and suggest a short plan for the day. Use only tasks from the list.",
                tools: [AIFunctionFactory.Create(GetTasks)])
            .WithTelemetry());
    }

    [Description("Gets the user's tasks for one day of the week.")]
    private static string[] GetTasks(DayOfWeek day)
    {
        return day == DayOfWeek.Monday
            ? ["Send the invoice (15 minutes)", "Prepare the demo (2 hours)", "Call the dentist (5 minutes)"]
            : [];
    }
}

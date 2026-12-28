using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_01_WhatAgentsAre;

// A small task board. The model knows nothing about it.
public static class TaskBoard
{
    private static readonly BoardTask[] Tasks =
    [
        new(3, "Order the kitchen tiles", WaitsForTaskId: null),
        new(8, "Lay the kitchen floor", WaitsForTaskId: 3),
        new(12, "Install the kitchen cabinets", WaitsForTaskId: 8),
        new(15, "Paint the hallway", WaitsForTaskId: null)
    ];

    [Description("Gets one task from the task board: its title and the ID of the task it waits for.")]
    public static BoardTask? GetTask(int taskId)
    {
        return Tasks.FirstOrDefault(task => task.Id == taskId);
    }
}

public record BoardTask(int Id, string Title, int? WaitsForTaskId);

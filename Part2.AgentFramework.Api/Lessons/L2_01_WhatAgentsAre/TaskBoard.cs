// Agent'ın tool ile okuduğu örnek görevleri içerir.

using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_01_WhatAgentsAre;

// Küçük bir görev panosu. Model onun hakkında hiçbir şey bilmez.
public static class TaskBoard
{
    private readonly static BoardTask[] Tasks =
    [
        new(3, "Mutfak fayanslarını sipariş et", WaitsForTaskId: null),
        new(8, "Mutfak zeminini döşe", WaitsForTaskId: 3),
        new(12, "Mutfak dolaplarını monte et", WaitsForTaskId: 8),
        new(15, "Koridoru boya", WaitsForTaskId: null)
    ];

    [Description("Görev panosundan bir görev getirir: başlığını ve beklediği görevin ID'sini.")]
    public static BoardTask? GetTask(int taskId)
    {
        return Tasks.FirstOrDefault(task => task.Id == taskId);
    }
}

public record BoardTask(int Id, string Title, int? WaitsForTaskId);

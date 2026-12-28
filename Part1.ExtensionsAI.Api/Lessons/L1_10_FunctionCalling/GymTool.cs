using System.ComponentModel;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class GymTool
{
    [Description("Returns the group classes of the gym for one day, with their start times.")]
    public static async Task<string[]> GetClassSchedule(DayOfWeek day, CancellationToken cancellationToken)
    {
        // A slow booking system. The wait makes the pause in the stream easy to see.
        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

        return day switch
        {
            DayOfWeek.Saturday => ["10:00 Yoga", "08:00 CrossFit", "14:00 Family Fitness"],
            DayOfWeek.Sunday => ["11:00 Pilates", "09:00 Gentle Yoga"],
            _ => ["18:00 Boxing", "07:00 Spin Class"]
        };
    }
}

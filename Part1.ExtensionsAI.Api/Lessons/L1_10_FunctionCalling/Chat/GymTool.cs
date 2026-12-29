// Spor salonunun ders programını döndüren, bilerek yavaş çalışan tool'u tanımlar.

using System.ComponentModel;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Chat;

public static class GymTool
{
    [Description("Spor salonunun bir gündeki grup derslerini başlangıç saatleriyle döndürür.")]
    public async static Task<string[]> GetClassSchedule(DayOfWeek day, CancellationToken cancellationToken)
    {
        // Yavaş bir rezervasyon sistemi. Bekleme, akıştaki duraklamayı görmeyi kolaylaştırır.
        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

        return day switch
        {
            DayOfWeek.Saturday => ["10:00 Yoga", "08:00 CrossFit", "14:00 Aile Fitness"],
            DayOfWeek.Sunday => ["11:00 Pilates", "09:00 Hafif Yoga"],
            _ => ["18:00 Boks", "07:00 Spinning"]
        };
    }
}

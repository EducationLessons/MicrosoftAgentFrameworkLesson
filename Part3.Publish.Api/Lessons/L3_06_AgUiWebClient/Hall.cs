// Agent'ların sunucudaki tool'u: bu akşam için boş koltuklar.

using System.ComponentModel;

namespace Part3.Publish.Api.Lessons.L3_06_AgUiWebClient;

public static class Hall
{
    [Description("Bu akşamki bir film için boş koltukları döndürür.")]
    public static string GetFreeSeats([Description("Filmin adı")] string film)
    {
        return film.Contains("Ay İstasyonu", StringComparison.OrdinalIgnoreCase) ? "A2, B3, C5" : "Bu akşam böyle bir film yok.";
    }
}

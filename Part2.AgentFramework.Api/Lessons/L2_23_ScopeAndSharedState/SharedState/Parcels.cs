// Dersin örnek verisi: her müşterinin kargosu.

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.SharedState;

internal static class Parcels
{
    public static string FindFor(string? customer)
    {
        return customer switch
        {
            "Ayşe" => "P-1001, bahçe sandalyesi, yarın gelecek",
            "Mehmet" => "P-2002, koşu ayakkabısı, cuma günü gelecek",
            _ => "Kargo bulunamadı"
        };
    }
}

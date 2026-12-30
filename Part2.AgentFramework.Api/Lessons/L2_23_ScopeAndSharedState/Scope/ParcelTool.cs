// 02 ve 03 numaralı dosyaların kullandığı tool.

using System.ComponentModel;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.Scope;

internal static class ParcelTool
{
    [Description("Bir kargonun güncel durumunu döndürür.")]
    public static string GetParcelStatus([Description("Takip numarası, örneğin P-1001")] string trackingNumber)
    {
        return trackingNumber == "P-1001" ? "Dağıtımda, bugün teslim edilecek" : "Bilinmeyen takip numarası";
    }
}

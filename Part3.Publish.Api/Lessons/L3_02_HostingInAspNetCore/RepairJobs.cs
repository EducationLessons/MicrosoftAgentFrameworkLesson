// Scoped bir servis: her istek kendi nesnesini alır. DbContext de böyle kaydedilir.

using System.ComponentModel;

namespace Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;

public class RepairJobs
{
    // Hangi nesnenin çalıştığını görmek için. Yalnızca ders içindir.
    public Guid InstanceId { get; } = Guid.NewGuid();

    [Description("Bir tamir işinin durumunu döndürür.")]
    public string GetStatus([Description("İş numarası, örneğin B-17")] string jobNumber) => jobNumber switch
    {
        "B-17" => "Fren balataları değişti, bisiklet hazır.",
        "B-18" => "Yedek tekerlek bekleniyor, cuma günü gelecek.",
        _ => "Bu numarayla bir iş yok."
    };
}

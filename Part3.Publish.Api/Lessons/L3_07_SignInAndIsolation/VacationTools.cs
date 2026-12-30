// İzin verileri ve tool'lar. Her istek kendi VacationTools nesnesini oluşturur.

using System.ComponentModel;

namespace Part3.Publish.Api.Lessons.L3_07_SignInAndIsolation;

// Bir istek için bir nesne. Kullanıcı ID'si token'dan gelir, bu yüzden model onu seçemez.
public class VacationTools(string userId)
{
    private readonly static Dictionary<string, int> DaysLeft = new() { ["elif"] = 12, ["murat"] = 4 };

    // Talep numarası ve talebi yapan çalışan.
    public static IReadOnlyDictionary<string, string> OpenRequests { get; } =
        new Dictionary<string, string> { ["V-1"] = "elif", ["V-2"] = "murat" };

    [Description("Giriş yapan kullanıcının kaç gün izni kaldığını döndürür.")]
    public int GetMyVacationDays() => DaysLeft.GetValueOrDefault(userId);

    [Description("Bir izin talebini onaylar.")]
    public string ApproveRequest([Description("Talep numarası, örneğin V-1")] string requestNumber)
    {
        if (!OpenRequests.TryGetValue(requestNumber, out string? employee))
        {
            return "Bu numarayla bir talep yok.";
        }

        // Rol, işleme genel olarak izin verir. Bu kontrol ise yalnızca bu talep içindir.
        return employee == userId
            ? "İzin verilmedi: kimse kendi talebini onaylayamaz."
            : $"{employee} tarafından yapılan {requestNumber} numaralı talep onaylandı.";
    }

    [Description("Bir çalışanın kaç gün izni kaldığını döndürür.")]
    public static int GetVacationDays([Description("Çalışanın adı, küçük harflerle")] string employee) =>
        DaysLeft.GetValueOrDefault(employee);
}

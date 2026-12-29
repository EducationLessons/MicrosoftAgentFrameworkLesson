// Hata örneklerinde kullanılan, bilerek başarısız olabilen kargo tool'larını tanımlar.

using System.ComponentModel;
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.ErrorHandling;

public static partial class ParcelTools
{
    public readonly static AITool[] All =
    [
        AIFunctionFactory.Create(TrackParcel),
        AIFunctionFactory.Create(CountParcels)
    ];

    // Açıklama biçimden söz etmez, bu yüzden model onu tahmin etmek zorundadır.
    [Description("Bir kargonun nerede olduğunu döndürür.")]
    private static string TrackParcel(string trackingNumber)
    {
        if (!TrackingNumberFormat().IsMatch(trackingNumber))
        {
            throw new ParcelInputException("Takip numarası PX- ve beş rakamdan oluşur. 7 numaralı kargonun numarası PX-00007'dir.");
        }

        return trackingNumber == "PX-00042" ? "Dağıtıma çıktı" : "Bilinmeyen kargo";
    }

    // Klasör mevcut değildir, bu yüzden bu tool her zaman başarısız olur.
    [Description("Bir yılda kaç kargo gönderildiğini döndürür.")]
    private static int CountParcels(int year)
    {
        return File.ReadAllLines($"/srv/parcel-archive/{year}.csv").Length;
    }

    [GeneratedRegex(@"^PX-\d{5}$")]
    private static partial Regex TrackingNumberFormat();
}

// Mesajı model için yazılmıştır: girdinin nasıl düzeltileceğini söyler.
public class ParcelInputException(string message) : Exception(message);

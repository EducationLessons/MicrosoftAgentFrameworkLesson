// Ekip etkinliği için salt okunur tool'ları ve bellekteki küçük veriyi tanımlar.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

// Her tool yalnızca okur; bu yüzden hiçbir çalıştırma rezervasyon ya da ödeme yapamaz.
internal static class EventTools
{
    public static IList<AITool> All { get; } =
    [
        AIFunctionFactory.Create(GetTeam),
        AIFunctionFactory.Create(GetVenues),
        AIFunctionFactory.Create(GetLunches),
        AIFunctionFactory.Create(GetActivities)
    ];

    [Description("Ekibin büyüklüğünü, ihtiyaçlarını ve herkesin uygun olduğu tarihleri getirir.")]
    private static Team GetTeam()
    {
        return new Team(14, "bir tekerlekli sandalye, üç vejetaryen, glutensiz beslenen bir kişi", ["2027-05-19", "2027-05-26"]);
    }

    [Description("Mekânları kapasite, basamaksız erişim, EUR olarak günlük fiyat ve boş tarihlerle getirir.")]
    private static Venue[] GetVenues()
    {
        return
        [
            new Venue("Tekne Evi", 20, false, 300, ["2027-05-12", "2027-05-19"]),
            new Venue("Eski Değirmen", 16, true, 420, ["2027-05-12", "2027-05-26"]),
            new Venue("Şehir Loftu", 12, true, 250, ["2027-05-19", "2027-05-26"])
        ];
    }

    [Description("Öğle yemeği seçeneklerini EUR olarak kişi başı fiyatla getirir.")]
    private static Offer[] GetLunches()
    {
        return
        [
            new Offer("Pizza büfesi", 16, "vejetaryen yemek var, glutensiz yemek yok"),
            new Offer("Bahçe büfesi", 22, "vejetaryen ve glutensiz yemek var"),
            new Offer("Mangal", 19, "glutensiz yemek var, vejetaryen yemek yok")
        ];
    }

    [Description("Aktiviteleri EUR olarak kişi başı fiyatla getirir.")]
    private static Offer[] GetActivities()
    {
        return
        [
            new Offer("Kano turu", 25, "tekerlekli sandalyeye uygun değil"),
            new Offer("Yemek atölyesi", 38, "tekerlekli sandalyeye uygun"),
            new Offer("Şehir bilgi yarışması", 12, "tekerlekli sandalyeye uygun")
        ];
    }
}

internal sealed record Team(int People, string Needs, string[] PossibleDates);

internal sealed record Venue(string Name, int Capacity, bool StepFree, int PricePerDay, string[] FreeDates);

internal sealed record Offer(string Name, int PricePerPerson, string Notes);

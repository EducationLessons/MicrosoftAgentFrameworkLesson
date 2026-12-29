// Aranacak kahve makinesi destek makalelerini içerir.

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public static class SampleArticles
{
    public readonly static SampleArticle[] All =
    [
        new(1, "Hata E47", "Makine su haznesini bulamıyor. Hazneyi çıkarın ve tık sesi gelene kadar yerine itin."),
        new(2, "Hata E41", "Damlama tepsisi dolu. Boşaltın, kurulayın ve yerine takın."),
        new(3, "Hata E74", "Öğütücü tıkanmış. Makineyi kapatın ve çekirdekleri çıkarın."),
        new(4, "Kahveniz yeterince sıcak değil", "Önce fincanı ısıtın ve menüden daha yüksek bir demleme sıcaklığı seçin."),
        new(5, "Kahvenizin tadı acı", "Daha kalın bir öğütme seçin ya da daha az kahve kullanın."),
        new(6, "Kireci temizleyin", "İki ayda bir kireç çözücüyle temizleme programını çalıştırın. Sert suda bunu daha sık yapmak gerekir."),
        new(7, "Süt köpüğü çok ince", "Daha yağlı, soğuk süt kullanın ve her kullanımdan sonra süt borusunu temizleyin."),
        new(8, "Demleme ünitesini temizleyin", "Üniteyi haftada bir çıkarın ve sabun kullanmadan ılık suyla durulayın.")
    ];
}

public record SampleArticle(int Id, string Title, string Body);

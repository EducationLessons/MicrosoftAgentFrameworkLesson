// Arama örneklerinde kullanılan yardım makalelerini içerir.

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch;

public static class HelpArticles
{
    public readonly static HelpArticle[] All =
    [
        new("Parolanızı sıfırlayın", "Oturum açma sayfasını açın, Parolamı unuttum'u seçin ve e-posta adresinize gönderdiğimiz bağlantıyı izleyin."),
        new("Ofis Wi-Fi ağına bağlanın", "Office-Staff ağını seçin ve iş hesabınızla oturum açın. Misafirler Office-Guest ağını kullanır."),
        new("VPN ile evden çalışın", "Ofis dışından dahili web sitelerini ya da paylaşılan klasörleri açmadan önce VPN uygulamasını başlatın."),
        new("Yeni bir dizüstü bilgisayar isteyin", "Dizüstü bilgisayarlar dört yılda bir yenilenir. Yöneticinizden donanım mağazasındaki isteği onaylamasını isteyin."),
        new("Yazdırırken çıkan E-4012 hatasını giderin", "Yazıcının yazdırma sunucusuyla bağlantısı kesildi. Yazıcıyı yeniden başlatın ve belgeyi tekrar gönderin."),
        new("Yazdırırken çıkan E-4021 hatasını giderin", "Kâğıt tepsisi boş ya da kapanmamış. Kâğıt ekleyin, tepsiyi kapatın ve yazıcıda OK tuşuna basın."),
        new("Takviminizi bir iş arkadaşınızla paylaşın", "Takvim ayarlarını açın, Paylaş'ı seçin ve randevularınızı kimlerin görebileceğini ya da değiştirebileceğini belirleyin."),
        new("Şüpheli bir e-postayı bildirin", "Bağlantıları ya da ekleri açmayın. Posta uygulamasında Kimlik avı bildir'i seçin; güvenlik ekibi mesajı inceler.")
    ];
}

public record HelpArticle(string Title, string Text);

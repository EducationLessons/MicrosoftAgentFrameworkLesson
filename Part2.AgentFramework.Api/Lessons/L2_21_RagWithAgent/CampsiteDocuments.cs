// Kamp alanının örnek belgelerini içerir.

namespace Part2.AgentFramework.Api.Lessons.L2_21_RagWithAgent;

public record CampsiteDocument(string Name, string Link, string Text);

public static class CampsiteDocuments
{
    public readonly static CampsiteDocument[] All =
    [
        new("Giriş ve çıkış", "https://example.com/arrival", "Giriş 15:00 ile 20:00 arasındadır. Daha geç gelecekseniz 18:00'den önce bizi arayın, anahtarınızı kapıdaki kutuya bırakalım. Yerinizi 11:00'e kadar boşaltın."),
        new("Fiyatlar", "https://example.com/prices", "Çadır yeri iki kişi için gecelik 24 eurodur. Karavan yeri 32 eurodur. Her ek kişi 7 euro öder."),
        new("Köpekler", "https://example.com/dogs", "Her yerde en fazla iki köpek kalabilir. Bir köpek gecelik 4 eurodur ve tasmalı olmalıdır. Köpekler göl plajına giremez."),
        new("Kamp ateşi ve mangal", "https://example.com/fire", "Açık ateş yalnızca göl kenarındaki ortak ateş alanında yakılabilir. Kendi yerinizde gazlı mangal kullanabilirsiniz. Kömür yasaktır."),
        new("Rezervasyon iptali", "https://example.com/cancelling", "İptal, girişten 14 gün öncesine kadar ücretsizdir. Sonrasında ücretin yarısını ödersiniz. Hiç gelmezseniz tamamını ödersiniz.")
    ];
}

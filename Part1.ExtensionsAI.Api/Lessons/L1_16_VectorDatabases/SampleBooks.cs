// Örneklerde kullanılan kitapları içerir.

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases;

public static class SampleBooks
{
    public readonly static SampleBook[] All =
    [
        new(1, "Son Deniz Feneri", "Roman", 2, "Yaşlı bir adam küçük bir adada tek başına yaşar ve artık hiçbir geminin ihtiyaç duymadığı bir ışığa bakar."),
        new(2, "Dokuzuncu Peronda Cinayet", "Polisiye", 0, "Bir dedektifin, karda mahsur kalan trendeki bir yolcuyu kimin öldürdüğünü bulmak için tek bir gecesi vardır."),
        new(3, "Sessiz Tanık", "Polisiye", 3, "Bir yargıç, yirmi yıl önce bir suça tanık olan birinden mektuplar alır."),
        new(4, "Yeni Başlayanlar İçin Ekmek", "Yemek", 4, "İlk ekmekleriniz için un, su, tuz ve bolca sabır içeren basit tarifler."),
        new(5, "Yirmi Dakikada Akşam Yemeği", "Yemek", 1, "Eve geç ve aç gelen yoğun aileler için hızlı yemekler."),
        new(6, "Balkonda Bir Bahçe", "Hobi", 2, "Apartman dairesinde yaşarken saksılarda domates, ot ve çiçek yetiştirmenin yolları."),
        new(7, "Yüksek Alplerde Yürüyüş", "Gezi", 0, "Haritaları, geceleme kulübeleri ve hava durumu tavsiyeleriyle on iki dağ rotası."),
        new(8, "Avrupa'nın Yavaş Trenleri", "Gezi", 5, "Acelesi olmayanlar için küçük kasabalardan geçen tren yolculukları."),
        new(9, "Yedinci Koloni", "Bilim kurgu", 1, "Mars'taki ilk aileler, bir sonraki toz fırtınasından önce hava sistemlerini onarmak zorundadır."),
        new(10, "Yalan Söylemeyi Öğrenen Robot", "Bilim kurgu", 2, "Bir ev robotu, baktığı çocuğu korumak için bir sır saklar.")
    ];
}

public record SampleBook(int Id, string Title, string Genre, int CopiesLeft, string Description);

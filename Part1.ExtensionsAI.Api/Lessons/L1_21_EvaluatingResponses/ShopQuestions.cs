// Değerlendirmede kullanılan soruları, beklenen bilgileri ve referans cevapları içerir.

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses;

public static class ShopQuestions
{
    // Her soruda, programın arayabileceği bir bilgi ve hakemin karşılaştırabileceği tam bir cevap vardır.
    public readonly static ShopQuestion Return = new(
        "Bir ceketi iade etmek için ne kadar sürem var ve ücreti nedir?",
        "30 gün",
        "İade için teslimattan itibaren 30 gün süreniz var. İade ücretsizdir ve para iadesi en fazla 5 iş günü sürer.");

    public readonly static ShopQuestion[] All =
    [
        Return,
        new("Standart kargo ücreti ne kadar?",
            "4,99",
            "Standart kargo 4,99 eurodur. 50 euronun üzerindeki siparişlerde ücretsizdir. Teslimat 2 ile 4 iş günü sürer."),
        new("Siparişimin adresini hâlâ değiştirebilir miyim?",
            "2 saat",
            "Evet, siparişten sonraki 2 saat içinde Siparişlerim sayfasından. Sonrasında destek ekibiyle iletişime geçin.")
    ];
}

public record ShopQuestion(string Question, string Fact, string Reference);

// Örneklerin ortak kullandığı hazır kütüphane sohbetini oluşturur.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_ReducingChatHistory;

public static class SampleConversation
{
    // Bir system mesajı ve tamamlanmış altı tur. Her çağrı, yeni mesajlarla yeni bir liste alır.
    public static List<ChatMessage> Create()
    {
        return
        [
            new(ChatRole.System, "Sen bir kütüphanecisin. En fazla üç kısa cümleyle cevap ver."),

            new(ChatRole.User, "Merhaba! Kızım için kitap arıyorum. 9 yaşında, hayvanları çok seviyor ve örümceklerden ödü kopuyor."),
            new(ChatRole.Assistant, "Hoş geldiniz! Hayvan hikâyeleri 9 yaşındaki bir çocuk için harika bir başlangıç. Önerilerimde örümceklere yer vermeyeceğim."),

            new(ChatRole.User, "The Wild Robot'u zaten okudu. Kütüphane kartı numaram 48213."),
            new(ChatRole.Assistant, "Teşekkürler, 48213 numaralı kartı buldum. The Wild Robot'u bildiğine göre ikinci kitapla, The Wild Robot Escapes ile devam edebilir."),

            new(ChatRole.User, "İyi fikir. Burada var mı?"),
            new(ChatRole.Assistant, "Evet, ikinci katta J-512 rafında bir kopya var. Sizin için perşembe saat 18:00'e kadar ayırabilirim."),

            new(ChatRole.User, "Lütfen ayırın. Ne kadar süre bizde kalabilir?"),
            new(ChatRole.Assistant, "Sizin için ayırdım. 21 gün sizde kalabilir ve süreyi iki kez uzatabilirsiniz. Geciken kitabın ücreti günde 25 senttir."),

            new(ChatRole.User, "Çocuklar için okuma etkinlikleriniz de var mı?"),
            new(ChatRole.Assistant, "Evet, her cumartesi saat 11:00'de çocuk odasında okuma saati var. Ücretsizdir ve kendi kitabını getirebilir."),

            new(ChatRole.User, "Ben de onunla gelebilir miyim, yoksa ebeveynler dışarıda mı bekliyor?"),
            new(ChatRole.Assistant, "Ebeveynler kalabilir. Odanın arkasında sandalyeler var, birinci katta da kahve bulabilirsiniz.")
        ];
    }
}

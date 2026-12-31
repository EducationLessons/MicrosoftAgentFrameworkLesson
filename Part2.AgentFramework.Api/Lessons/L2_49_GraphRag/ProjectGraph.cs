// Küçük bir yazılım ajansının örnek graph'ini içerir: 10 node ve aralarındaki 11 ilişki.

namespace Part2.AgentFramework.Api.Lessons.L2_49_GraphRag;

public record GraphNode(string Label, string Name, string Text);

public record GraphRelation(string From, string Type, string To);

public static class ProjectGraph
{
    // Vector index'in adı. Graph'i yükleyen ve arama yapan dosyalar aynı adı kullanır.
    public const string IndexName = "entries";

    // Metinlerde ilişki yoktur: bir kişinin metni projesini, bir projenin metni ekibini söylemez.
    public readonly static GraphNode[] Nodes =
    [
        new("Person", "Elif Kaya", "Elif Kaya backend developer'dır. C# yazar ve PostgreSQL bilir."),
        new("Person", "Marco Rossi", "Marco Rossi tasarımcıdır. Ekranları ve logoları çizer."),
        new("Person", "Aylin Demir", "Aylin Demir proje yöneticisidir. Müşterilerle o konuşur."),
        new("Person", "Jonas Berg", "Jonas Berg mobil developer'dır. iOS ve Android uygulamaları yazar."),
        new("Project", "Liman Sipariş", "Liman Sipariş, misafirlerin gelmeden önce yemek sipariş ettiği bir web sitesidir. 3 Mart'ta yayına girer."),
        new("Project", "Patika Haritası", "Patika Haritası, yürüyüş rotalarını internet olmadan gösteren bir mobil uygulamadır. 15 Haziran'da yayına girer."),
        new("Project", "Randevu Hattı", "Randevu Hattı, hastaların randevu aldığı ve SMS ile hatırlatma gönderen bir sistemdir. 1 Eylül'de yayına girer."),
        new("Customer", "Liman Kafe", "Liman Kafe, deniz kenarında iki şubesi olan bir kafedir."),
        new("Customer", "Çam Outdoor", "Çam Outdoor, kamp ve yürüyüş malzemeleri satan bir mağazadır."),
        new("Customer", "Kuzey Diş Kliniği", "Kuzey Diş Kliniği, dört diş hekiminin çalıştığı bir kliniktir.")
    ];

    public readonly static GraphRelation[] Relations =
    [
        new("Elif Kaya", "WORKS_ON", "Liman Sipariş"),
        new("Marco Rossi", "WORKS_ON", "Liman Sipariş"),
        new("Marco Rossi", "WORKS_ON", "Patika Haritası"),
        new("Jonas Berg", "WORKS_ON", "Patika Haritası"),
        new("Elif Kaya", "WORKS_ON", "Randevu Hattı"),
        new("Aylin Demir", "MANAGES", "Liman Sipariş"),
        new("Aylin Demir", "MANAGES", "Patika Haritası"),
        new("Aylin Demir", "MANAGES", "Randevu Hattı"),
        new("Liman Kafe", "ORDERED", "Liman Sipariş"),
        new("Çam Outdoor", "ORDERED", "Patika Haritası"),
        new("Kuzey Diş Kliniği", "ORDERED", "Randevu Hattı")
    ];
}

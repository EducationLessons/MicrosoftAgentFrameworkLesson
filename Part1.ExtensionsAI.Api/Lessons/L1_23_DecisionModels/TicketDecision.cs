// Bir destek kaydı için modele sorulan soruları ve cevapların türlerini tanımlar.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;

// Soru başına bir property.
public record TicketDecision(TicketCategory Category, double RefundProbability, double Urgency)
{
    // Tek bir çağrıyı değil, soruları tanımlar. Bu yüzden bir kez oluşturup her destek kaydı için kullanırız.
    public static DecisionDefinition<TicketDecision> Definition { get; } = DecisionDefinition<TicketDecision>.Create(builder =>
    {
        builder.Choice(decision => decision.Category, "Müşterinin asıl sorunu nedir?");
        builder.BinaryProbability(decision => decision.RefundProbability, "Müşteri para iadesi mi istiyor?");
        builder.ExpectedScore(
            decision => decision.Urgency,
            [
                new("low", "Normal işlem sırasını bekleyebilir."),
                new("medium", "Bugün ele alınmalı."),
                new("high", "Hemen ilgilenilmesi gerekiyor.")
            ],
            "Destek kaydı ne kadar acil?");
    });
}

// Açıklamalar modele her seçeneğin ne anlama geldiğini söyler.
public enum TicketCategory
{
    [Description("Ödeme, fatura ya da ücretlendirme sorunları.")]
    Billing,

    [Description("Ürün kusurları, hatalar ya da kesintiler.")]
    Technical,

    [Description("Oturum açma, profil ya da hesap erişimi.")]
    Account
}

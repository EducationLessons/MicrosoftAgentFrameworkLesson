// Script'i olan bir skill'i tek bir C# sınıfında tanımlar.

using System.Collections.Concurrent;
using System.ComponentModel;
using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_14_AgentSkills;

internal sealed class ExpenseClaimSkill : AgentClassSkill<ExpenseClaimSkill>
{
    // Bellekte duran, gerçek olmayan bir masraf sistemi.
    private readonly static ConcurrentQueue<string> Claims = new();

    public static string[] SubmittedClaims => [.. Claims];

    public override AgentSkillFrontmatter Frontmatter { get; } = new(
        "expense-claim",
        "Bir çalışanın masraf talebini gönderir. Kullanıcı bir masrafın geri ödenmesini istediğinde kullan.");

    protected override string Instructions =>
        "`submit-claim` script'ini tutar ve kısa bir açıklamayla çalıştır. "
        + "Onayı metinde sorma, uygulama bir kişiden ister. Sonucu tek cümleyle bildir.";

    [AgentSkillScript("submit-claim")]
    [Description("Bir masraf talebi gönderir.")]
    private static string SubmitClaim([Description("Euro cinsinden tutar.")] decimal amount, string description)
    {
        // Değerleri model yazdı, bu yüzden script onları yeniden kontrol eder.
        if (amount is <= 0 or > 500)
        {
            return "Reddedildi: tutar 0 ile 500 euro arasında olmalı.";
        }

        Claims.Enqueue(FormattableString.Invariant($"{amount} euro: {description}"));
        return "Talep gönderildi.";
    }
}

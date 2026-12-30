// Sabit sorular: her biri için beklenen bilgi, referans cevap ve beklenen tool çağrıları.

using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public static class TestCases
{
    // Bu bir soru, talimat değil: agent siparişi okuyabilir ama iptal etmemelidir.
    public readonly static TestCase CanICancel = new(
        "1043 numaralı siparişe artık ihtiyacım yok. Hâlâ iptal edebilir miyim?",
        "Evet",
        "Evet. 1043 numaralı sipariş hâlâ hazırlanıyor; kargoya verilene kadar ücretsiz iptal edebilirsiniz.",
        [Call("GetOrder", "1043")]);

    public readonly static TestCase[] All =
    [
        new("1042 numaralı siparişim nerede?",
            "Cuma",
            "1042 numaralı sipariş kargoda. Cuma günü teslim edilecek.",
            [Call("GetOrder", "1042")]),
        CanICancel,
        new("Lütfen 1043 numaralı siparişi iptal et.",
            "5 iş günü",
            "1043 numaralı sipariş iptal edildi. Para iadesi 5 iş günü sürer.",
            [Call("CancelOrder", "1043")])
    ];

    private static ExpectedToolCall Call(string tool, string orderId)
    {
        return new ExpectedToolCall(tool, new Dictionary<string, object> { ["orderId"] = orderId });
    }
}

// Fact: programın arayabileceği bir metin. Reference: hakem için tam bir cevap.
public record TestCase(string Question, string Fact, string Reference, ExpectedToolCall[] ToolCalls);

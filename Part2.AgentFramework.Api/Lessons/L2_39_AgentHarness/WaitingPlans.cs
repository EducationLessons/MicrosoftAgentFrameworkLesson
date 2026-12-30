// Onay bekleyen planların session'larını saklar; 03 ve 04 numaralı dosyalar bunu kullanır.

using System.Collections.Concurrent;
using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

// Her planın session'ını biri onaylayana kadar tutar. API yeniden başlatılınca silinir.
internal static class WaitingPlans
{
    private readonly static ConcurrentDictionary<Guid, AgentSession> Sessions = new();

    public static Guid Add(AgentSession session)
    {
        var planId = Guid.NewGuid();
        Sessions[planId] = session;

        return planId;
    }

    // Planı siler, böylece kimse onu iki kez başlatamaz.
    public static AgentSession? Take(Guid planId)
    {
        return Sessions.TryRemove(planId, out AgentSession? session) ? session : null;
    }
}

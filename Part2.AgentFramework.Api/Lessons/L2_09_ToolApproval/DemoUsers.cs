// Örnekteki kullanıcıları ve kimin onay verebileceğini tanımlar.

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

// Örnek, oturum açmadan çalışsın diye gerçek bir girişin yerini tutar. Gerçek anahtarları asla kodda tutmayın.
internal static class DemoUsers
{
    private readonly static Dictionary<string, DemoUser> UsersByKey = new()
    {
        ["demo-key-employee"] = new DemoUser("Çalışan", CanApprove: false),
        ["demo-key-manager"] = new DemoUser("Yönetici", CanApprove: true)
    };

    public static DemoUser? Find(string? key)
    {
        return key is null ? null : UsersByKey.GetValueOrDefault(key);
    }
}

internal sealed record DemoUser(string Name, bool CanApprove);

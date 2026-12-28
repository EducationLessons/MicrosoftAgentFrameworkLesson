namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

// Stands in for a real login, so that the sample runs without one. Never keep real keys in code.
internal static class DemoUsers
{
    private static readonly Dictionary<string, DemoUser> UsersByKey = new()
    {
        ["demo-key-employee"] = new DemoUser("Employee", CanApprove: false),
        ["demo-key-manager"] = new DemoUser("Manager", CanApprove: true)
    };

    public static DemoUser? Find(string? key)
    {
        return key is null ? null : UsersByKey.GetValueOrDefault(key);
    }
}

internal sealed record DemoUser(string Name, bool CanApprove);

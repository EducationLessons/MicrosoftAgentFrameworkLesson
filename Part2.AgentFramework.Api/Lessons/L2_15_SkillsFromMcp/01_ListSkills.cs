// Sunucunun sunduğu skill'leri ve dosyalarını listeler. Model çağrılmaz.

// MCP SDK'sının skill desteği deneyseldir ve sonraki sürümlerde değişebilir.
#pragma warning disable MCPEXP005

using ModelContextProtocol.Client;
using ModelContextProtocol.Extensions.Skills;

namespace Part2.AgentFramework.Api.Lessons.L2_15_SkillsFromMcp;

public static class ListSkills
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/list-skills", ListAsync);
    }

    private async static Task<ListSkillsResponse[]> ListAsync(SkillsMcpServer server, CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);

        // Sunucuya "skills/list" isteğini gönderir. Liste, dosyaların içeriğini değil yalnızca adreslerini taşır.
        IList<Skill> skills = await mcpClient.ListSkillsAsync(cancellationToken: cancellationToken);

        return [.. skills.Select(skill => new ListSkillsResponse(
            skill.Name,
            skill.Description,
            [.. (skill.Resources.Entries ?? []).Select(file => file.Uri)]))];
    }
}

public record ListSkillsResponse(string? Name, string? Description, string[] Files);

// Skill sunucusuna ulaşılamadığında ya da sunucu skill sunmadığında anlaşılır bir yanıt döndürür.

#pragma warning disable MCPEXP005

using ModelContextProtocol.Client;
using ModelContextProtocol.Extensions.Skills;

namespace Part2.AgentFramework.Api.Lessons.L2_15_SkillsFromMcp;

public static class ServerNotReachable
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/server-not-reachable", CheckAsync);
    }

    private async static Task<IResult> CheckAsync(SkillsMcpServer server, CancellationToken cancellationToken)
    {
        try
        {
            await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);

            // Skill desteği olmayan bir sunucuda UseMcpSkills hata vermez: agent skill'siz çalışır. Bu yüzden biz kontrol ederiz.
            if (!mcpClient.ServerCapabilities.SupportsSkills())
            {
                return Results.Problem("Bu MCP sunucusu skill sunmuyor.", statusCode: StatusCodes.Status502BadGateway);
            }

            IList<Skill> skills = await mcpClient.ListSkillsAsync(cancellationToken: cancellationToken);
            return Results.Ok(skills.Select(skill => skill.Name));
        }
        catch (Exception exception) when (exception is HttpRequestException or TimeoutException)
        {
            // Skill'ler olmadan agent çalıştırılmaz: kuralları bilmeden cevap verirdi.
            return Results.Problem("Skill sunucusuna ulaşılamıyor. Lütfen daha sonra yeniden deneyin.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}

// Bu kişi ne yapabilir? Rol, hem endpoint'i (403) hem de agent'ın aldığı tool'ları belirler.

using System.Security.Claims;
using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_07_SignInAndIsolation;

public static class ToolsByRole
{
    private const string ManagerPolicy = "VacationManager";

    public static void Register(WebApplicationBuilder builder)
    {
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(ManagerPolicy, policy => policy
                .AddAuthenticationSchemes(SignIn.Scheme)
                .RequireRole("manager"));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        // Bu endpoint yalnızca yöneticiler içindir. Diğer herkes 403 alır.
        lesson.MapGet("/open-requests", () => VacationTools.OpenRequests).RequireAuthorization(ManagerPolicy);

        // Bu endpoint herkes içindir, ama ikinci tool'u yalnızca yöneticiler alır.
        lesson.MapGet("/tools-by-role", AskAsync);
    }

    private async static Task<RoleReply> AskAsync(
        string message, ClaimsPrincipal user, IAuthorizationService authorization, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var vacation = new VacationTools(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
        List<AIFunction> tools = [AIFunctionFactory.Create(vacation.GetMyVacationDays)];

        AuthorizationResult isManager = await authorization.AuthorizeAsync(user, ManagerPolicy);
        if (isManager.Succeeded)
        {
            tools.Add(AIFunctionFactory.Create(vacation.ApproveRequest));
        }

        AIAgent agent = chatClient.AsAIAgent(
                name: "VacationOffice",
                instructions: "İzin işlerinde yardım et. Yalnızca tool'ları kullan. İş için bir tool'un yoksa bunu yapamayacağını söyle. Tek bir kısa cümleyle cevap ver.",
                tools: [.. tools])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(message, cancellationToken: cancellationToken);

        return new RoleReply(response.Text, tools.Select(tool => tool.Name));
    }
}

public record RoleReply(string Answer, IEnumerable<string> Tools);

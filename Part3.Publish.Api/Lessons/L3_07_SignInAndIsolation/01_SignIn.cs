// Kim çağırıyor? Token'ı doğrular ve kullanıcıyı endpoint'e verir. Token yoksa 401 döner.

using System.Security.Claims;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_07_SignInAndIsolation;

public static class SignIn
{
    public const string Scheme = "VacationApi";
    public const string EmployeePolicy = "Employee";

    public static void Register(WebApplicationBuilder builder)
    {
        // Issuer, audience ve imza anahtarını yapılandırmadan okur: Authentication:Schemes:VacationApi.
        builder.Services.AddAuthentication().AddJwtBearer(Scheme);

        // Yalnızca bu scheme'in token'ları geçerlidir ve token kullanıcının kim olduğunu söylemelidir.
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(EmployeePolicy, policy => policy
                .AddAuthenticationSchemes(Scheme)
                .RequireAuthenticatedUser()
                .RequireClaim(ClaimTypes.NameIdentifier));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/sign-in", AskAsync);
    }

    private async static Task<SignInReply> AskAsync(
        string question, ClaimsPrincipal user, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient.AsAIAgent(
                name: "VacationRules",
                instructions: "İzin, başlamadan iki hafta önce istenmelidir. Tek bir kısa cümleyle cevap ver.")
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new SignInReply(user.FindFirstValue(ClaimTypes.NameIdentifier)!, response.Text);
    }
}

public record SignInReply(string User, string Answer);

// Tool'u scoped bir servis kullanan agent'ı kaydeder: agent da scoped olmalıdır.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;

public static class ScopedTool
{
    private const string AgentName = "RepairTracker";
    private const string WrongAgentName = "RepairTrackerSingleton";

    public static void Register(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<RepairJobs>();

        // Doğru: her istek kendi agent'ını ve kendi RepairJobs nesnesini alır.
        builder.AddAIAgent(AgentName, CreateAgent, ServiceLifetime.Scoped);

        // Yanlış: varsayılan ömür singleton'dır. Tek bir RepairJobs, uygulama kapanana kadar bütün isteklere hizmet ederdi.
        builder.AddAIAgent(WrongAgentName, CreateAgent);
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/scoped-tool", AskAsync);
        lesson.MapGet("/scoped-tool-wrong", AskWrongAgent);
    }

    // Scoped kayıtta "services" isteğin scope'udur, singleton kayıtta ise uygulamanın kök provider'ıdır.
    private static AIAgent CreateAgent(IServiceProvider services, string name)
    {
        var jobs = services.GetRequiredService<RepairJobs>();

        return services.GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: name,
                instructions: "Tamir işlerinin durumunu yalnızca tool'dan öğren. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(jobs.GetStatus)])
            .WithTelemetry();
    }

    private async static Task<TrackerReply> AskAsync(
        string question, [FromKeyedServices(AgentName)] AIAgent agent, RepairJobs jobs, CancellationToken cancellationToken)
    {
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new TrackerReply(response.Text, jobs.InstanceId);
    }

    // Yalnızca ders için: gerçek bir endpoint, exception'ın metnini döndürmez.
    private static IResult AskWrongAgent(IServiceProvider services)
    {
        try
        {
            services.GetRequiredKeyedService<AIAgent>(WrongAgentName);
            return Results.Ok("Development dışında bu hata çıkmaz, sorun gizli kalır.");
        }
        catch (InvalidOperationException exception)
        {
            return Results.Problem(exception.Message, statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}

public record TrackerReply(string Answer, Guid RepairJobsInstance);

// Hosting paketiyle iki agent kaydeder. Endpoint, hangisini istediğini agent'ın adıyla söyler.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;

public static class TwoAgents
{
    private const string ReplyWriter = "ReplyWriter";
    private const string JobWriter = "JobWriter";

    public static void Register(WebApplicationBuilder builder)
    {
        // Kısa yol: ad ve talimat yeter, IChatClient'ı DI'dan kendisi alır.
        builder.AddChatClientAgent(
            name: ReplyWriter,
            instructions: "Bir bisiklet tamirhanesi adına müşteriye kibar bir cevap yaz. Tek bir kısa cümle yaz.");

        // Uzun yol: agent'ı siz oluşturursunuz. Tool, middleware ya da telemetry eklemek için bunu kullanın.
        builder.AddAIAgent(JobWriter, (services, name) => services
            .GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: name,
                instructions: "Müşterinin mesajını tamirci için en fazla on kelimelik bir iş notuna çevir.")
            .WithTelemetry());
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/two-agents", AskAsync);
    }

    private async static Task<MessageResult> AskAsync(
        string message,
        [FromKeyedServices(ReplyWriter)] AIAgent replyWriter,
        [FromKeyedServices(JobWriter)] AIAgent jobWriter,
        CancellationToken cancellationToken)
    {
        AgentResponse reply = await replyWriter.RunAsync(message, cancellationToken: cancellationToken);
        AgentResponse job = await jobWriter.RunAsync(message, cancellationToken: cancellationToken);

        return new MessageResult(reply.Text, job.Text);
    }
}

public record MessageResult(string ReplyToCustomer, string JobForMechanic);

// Web sayfasının agent'ı. Geçmiş sunucudadır, tarayıcıdan yalnızca kullanıcının yeni metni kabul edilir.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir.
#pragma warning disable MAAI001

using AGUI.Abstractions;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_06_AgUiWebClient;

public static class WebChat
{
    private const string AgentName = "WebChat";

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(
                    name: name,
                    instructions: "Bir sinemada çalışıyorsun. Boş koltukları yalnızca tool'dan öğren. Tek bir kısa cümleyle cevap ver.",
                    tools: [AIFunctionFactory.Create(Hall.GetFreeSeats)])
                .WithTelemetry())
            // Henüz giriş yok, bu yüzden konuşmaları ayıracak bir kullanıcı da yok. Bunu gerçek bir uygulamada yapmayın.
            .WithInMemorySessionStore(configureIsolation: options => options.DisableIsolationKeyProvider = true);
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapAGUIServer(AgentName, "/web-chat").AddEndpointFilter(KeepUserTextAsync);
    }

    private async static ValueTask<object?> KeepUserTextAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var input = context.GetArgument<RunAgentInput?>(0);

        // Geçmiş sunucuda olduğu için tarayıcının söyleyeceği tek şey vardır: kullanıcının yeni metni.
        if (input?.Messages is not [AGUIUserMessage { Content.IsText: true } message])
        {
            return Results.Problem("Metin içeren tek bir kullanıcı mesajı gönderin.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Yalnızca kabul ettiğimiz alanlarla yeni bir girdi. Tarayıcıdan gelen tool, state ve context alınmaz.
        context.Arguments[0] = new RunAgentInput { ThreadId = input.ThreadId, RunId = input.RunId, Messages = [message] };

        return await next(context);
    }
}

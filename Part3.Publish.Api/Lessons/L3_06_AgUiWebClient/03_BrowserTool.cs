// Tarayıcıda çalışan bir tool: model onu ister, sayfa çalıştırır, sonuç yeni bir istekle sunucuya döner.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir.
#pragma warning disable MAAI001

using System.Text.Json;
using AGUI.Abstractions;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_06_AgUiWebClient;

public static class BrowserTool
{
    private const string AgentName = "SeatMap";

    // Tool'u sunucu tanımlar, sayfa çalıştırır. Böylece tarayıcı modele başka bir tool veremez.
    private readonly static AGUITool MarkSeat = new()
    {
        Name = "MarkSeat",
        Description = "Müşterinin gördüğü salon planında bir koltuğu işaretler.",
        Parameters = JsonElement.Parse("""{ "type": "object", "properties": { "seat": { "type": "string" } }, "required": ["seat"] }""")
    };

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(
                    name: name,
                    instructions: "Bir sinemada çalışıyorsun. Boş koltukları yalnızca tool'dan öğren. Müşterinin istediği koltuğu işaretle. Tek bir kısa cümleyle cevap ver.",
                    tools: [AIFunctionFactory.Create(Hall.GetFreeSeats)])
                .WithTelemetry())
            .WithInMemorySessionStore(configureIsolation: options => options.DisableIsolationKeyProvider = true);
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapAGUIServer(AgentName, "/browser-tool").AddEndpointFilter(KeepTextAndToolResultsAsync);
    }

    private async static ValueTask<object?> KeepTextAndToolResultsAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var input = context.GetArgument<RunAgentInput?>(0);

        if (input?.Messages is not { Count: > 0 } messages || !(IsUserText(messages) || IsToolResults(messages)))
        {
            return Results.Problem("Metin içeren tek bir kullanıcı mesajı ya da tarayıcı tool'larının sonuçlarını gönderin.", statusCode: StatusCodes.Status400BadRequest);
        }

        context.Arguments[0] = new RunAgentInput { ThreadId = input.ThreadId, RunId = input.RunId, Messages = messages, Tools = [MarkSeat] };

        return await next(context);
    }

    private static bool IsUserText(IList<AGUIMessage> messages) => messages is [AGUIUserMessage { Content.IsText: true }];

    private static bool IsToolResults(IList<AGUIMessage> messages) => messages.All(message => message is AGUIToolMessage { Content.IsText: true });
}

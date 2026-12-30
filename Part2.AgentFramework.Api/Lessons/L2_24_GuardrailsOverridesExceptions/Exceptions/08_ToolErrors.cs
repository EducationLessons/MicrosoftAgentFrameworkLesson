// Hata veren bir tool'da modelin ne gördüğünü, middleware olmadan ve middleware ile gösterir.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Exceptions;

public static class ToolErrors
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/tool-errors", CompareAsync);
    }

    private async static Task<ToolErrorsResponse> CompareAsync(string question, ToolErrorHandler handler, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient.AsAIAgent(
            name: "ParcelHelper",
            instructions: "Müşterilere kargoları konusunda yardım et. Kargo bilgilerini yalnızca tool'dan al. Tek bir kısa cümleyle cevap ver.",
            tools: [AIFunctionFactory.Create(GetParcel)]);

        AIAgent withHandler = agent
            .AsBuilder()
            .Use((_, context, next, token) => handler.HandleAsync(context, next, token))
            .Build();

        AgentResponse plain = await agent.WithTelemetry().RunAsync(question, cancellationToken: cancellationToken);
        AgentResponse handled = await withHandler.WithTelemetry().RunAsync(question, cancellationToken: cancellationToken);

        return new ToolErrorsResponse(ToolErrorRun.From(plain), ToolErrorRun.From(handled));
    }

    // Çalışmayan bir veritabanının yerine geçer. Mesajda, dışarıdan kimsenin görmemesi gereken bir ayrıntı var.
    [Description("Bir kargonun durumunu döndürür.")]
    private static string GetParcel([Description("Kargo kodu")] string code) =>
        throw new InvalidOperationException($"{code}, db-parcels.internal üzerinden parcel_admin kullanıcısıyla okunamadı.");
}

public record ToolErrorsResponse(ToolErrorRun WithoutHandler, ToolErrorRun WithHandler);

public record ToolErrorRun(string Answer, string?[] ToolResultsSentToModel)
{
    public static ToolErrorRun From(AgentResponse response)
    {
        IEnumerable<string?> results = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionResultContent>()
            .Select(content => content.Result?.ToString());

        return new ToolErrorRun(response.Text, [.. results]);
    }
}

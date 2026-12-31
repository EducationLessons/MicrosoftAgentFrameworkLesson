// Aynı soruyu iki agent'a sorar ve input token'ları karşılaştırır: biri yirmi tool'un hepsini gönderir, diğeri yalnızca loader tool ile başlar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_42_DynamicTools;

public static class CompareTokens
{
    private const string Instructions = "Bir internet mağazasının müşterilerine yardım et. Bir ya da iki kısa cümleyle cevap ver. Yalnızca tool'ların döndürdüğü bilgileri kullan.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-tokens", CompareAsync);
    }

    private async static Task<CompareTokensResponse> CompareAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Bu agent her model çağrısında yirmi tool'un hepsini gönderir.
        var allToolsLog = new ModelCallLog();
        AIAgent allToolsAgent = allToolsLog.Wrap(chatClient)
            .AsAIAgent(name: "AllToolsAssistant", instructions: Instructions, tools: StoreTools.All)
            .WithTelemetry();

        // Bu agent tek bir tool ile başlar ve yalnızca gereken grubu yükler.
        var loaderLog = new ModelCallLog();
        AIAgent loaderAgent = loaderLog.Wrap(chatClient)
            .AsAIAgent(
                name: "LoaderAssistant",
                instructions: Instructions + " Tek bir tool ile başlarsın. Bir soru elinde olmayan bir tool gerektirdiğinde önce LoadTools'u çağır. Tool gerektirmeyen sorularda hiçbir grup yükleme.",
                tools: [ToolLoader.Tool])
            .WithTelemetry();

        AgentResponse allToolsAnswer = await allToolsAgent.RunAsync(question, cancellationToken: cancellationToken);
        AgentResponse loaderAnswer = await loaderAgent.RunAsync(question, cancellationToken: cancellationToken);

        return new CompareTokensResponse(
            RunTokens.From(allToolsAnswer, allToolsLog),
            RunTokens.From(loaderAnswer, loaderLog));
    }
}

public record CompareTokensResponse(RunTokens AllTools, RunTokens LoaderTool);

// Bir çalıştırmanın cevabı, her model çağrısının tool ve input token sayısı, ve toplam.
public record RunTokens(string Answer, int[] ToolsPerCall, long[] InputTokensPerCall, long TotalInputTokens)
{
    public static RunTokens From(AgentResponse response, ModelCallLog log)
    {
        return new RunTokens(
            response.Text,
            [.. log.Calls.Select(call => call.Tools.Length)],
            [.. log.Calls.Select(call => call.InputTokens)],
            log.Calls.Sum(call => call.InputTokens));
    }
}

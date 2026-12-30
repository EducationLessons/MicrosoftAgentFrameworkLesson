// Çağıran, middleware ve tool, bir çalıştırma boyunca AgentRunOptions üzerinden veri paylaşır.

using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.SharedState;

public static class DataForOneRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/data-for-one-run", AskAsync);
    }

    // "customer" gerçek bir girişin yerini tutar. Kendi uygulamanızda müşteriyi kimliği doğrulanmış istekten alın.
    private async static Task<IResult> AskAsync(string? customer, string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(customer) || string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'customer' ve 'question' sorgu parametreleri zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ParcelHelper",
                instructions: "Müşterinin kargo sorularını tek bir kısa cümleyle cevapla.",
                tools: [AIFunctionFactory.Create(FindMyParcel)])
            .AsBuilder()
            .Use(MeasureTimeAsync)
            .Build()
            .WithTelemetry();

        // 1. Çağıran, müşteriyi yazar.
        var info = new RunInfo { Customer = customer };
        AgentResponse response = await agent.RunAsync(question, options: info.ToRunOptions(), cancellationToken: cancellationToken);

        // 4. Çağıran, tool'un ve middleware'in yazdıklarını okur.
        return Results.Ok(new OneRunResult(response.Text, info.ToolCalls, info.ElapsedMilliseconds));
    }

    // 2. Tool müşteriyi okur. Müşteri bir parametre olmadığı için model onu seçemez.
    [Description("Giriş yapmış müşterinin kargosunu bulur.")]
    private static string FindMyParcel()
    {
        RunInfo? info = RunInfo.Current;
        info?.ToolCalls += 1;
        return Parcels.FindFor(info?.Customer);
    }

    // 3. Middleware süreyi aynı nesneye yazar.
    private async static Task MeasureTimeAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options,
        Func<IEnumerable<ChatMessage>, AgentSession?, AgentRunOptions?, CancellationToken, Task> next, CancellationToken cancellationToken)
    {
        long start = Stopwatch.GetTimestamp();
        await next(messages, session, options, cancellationToken);
        RunInfo.From(options)?.ElapsedMilliseconds = (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    }
}

public record OneRunResult(string Answer, int ToolCalls, long ElapsedMilliseconds);

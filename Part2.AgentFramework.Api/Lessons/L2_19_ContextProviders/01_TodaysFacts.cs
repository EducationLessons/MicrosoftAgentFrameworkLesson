// Her çalıştırmaya günün bilgilerini (tarih ve yemekhane menüsü) ekleyen bir context provider yazar.

using System.Globalization;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_19_ContextProviders;

public static class TodaysFacts
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/todays-facts", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Agent'ın kendi talimatlarında ne tarih ne de menü var.
        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "CanteenAssistant",
                ChatOptions = new ChatOptions { Instructions = "Yemekhane sorularını tek bir kısa cümleyle cevapla." },
                AIContextProviders = [new TodaysMenuProvider()]
            })
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
        return Results.Ok(new TodaysFactsResponse(response.Text));
    }
}

internal sealed class TodaysMenuProvider : AIContextProvider
{
    private readonly static string[] Dishes = ["mercimek köftesi", "tavuklu pilav", "peynirli omlet"];

    // Her çalıştırmada, model çağrılmadan önce çalışır; bu yüzden bilgiler hep günceldir.
    protected override ValueTask<AIContext> ProvideAIContextAsync(InvokingContext context, CancellationToken cancellationToken = default)
    {
        DateTime today = DateTime.Now;
        string dish = Dishes[today.DayOfYear % Dishes.Length];

        // Bu metin, agent'ın kendi talimatlarının sonuna eklenir.
        return ValueTask.FromResult(new AIContext
        {
            Instructions = string.Create(CultureInfo.InvariantCulture, $"Bugünün tarihi {today:yyyy-MM-dd}. Bugün yemekhanede {dish} var.")
        });
    }
}

public record TodaysFactsResponse(string Answer);

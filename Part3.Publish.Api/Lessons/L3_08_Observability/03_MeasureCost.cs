// Kendi maliyet metriğimiz: tutar, özellik (feature) başına metriğe, müşteri başına span'e yazılır.

using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_08_Observability;

public class MeasureCost(IMeterFactory meterFactory)
{
    private const string MeterName = "FlowerShop.Cost";

    // OpenRouter'da openai/gpt-6-luna, Aralık 2026: bir milyon token 0,10 ve 0,50 dolar. Bu, token başına mikro dolar ile aynı sayıdır.
    private const double InputPrice = 0.10;
    private const double OutputPrice = 0.50;

    private readonly Counter<double> _cost = meterFactory.Create(MeterName)
        .CreateCounter<double>("flower_shop.ai.cost", "{microdollar}", "Model çağrılarının tahmini maliyeti");

    public static void Register(WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<MeasureCost>();
        builder.Services.AddOpenTelemetry().WithMetrics(metrics => metrics.AddMeter(MeterName));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/measure-cost", (string question, Feature feature, Guid customerKey, MeasureCost measureCost, [FromKeyedServices(FlowerAgent.Name)] AIAgent agent, CancellationToken cancellationToken) =>
            measureCost.AskAsync(question, feature, customerKey, agent, cancellationToken));
    }

    private async Task<CostReply> AskAsync(
        string question, Feature feature, Guid customerKey, AIAgent agent, CancellationToken cancellationToken)
    {
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
        double cost = Estimate(response.Usage);

        // Özellik sayısı azdır, bu yüzden metrik küçük kalır.
        _cost.Add(cost, new KeyValuePair<string, object?>("app.feature", feature.ToString()));

        // Binlerce müşteri olabilir, bu yüzden müşteri span'e yazılır. Anahtar rastgele bir ID'dir; asla ad ya da e-posta adresi değildir.
        Activity.Current?
            .SetTag("app.feature", feature.ToString())
            .SetTag("app.ai.cost_microdollars", cost)
            .SetTag("enduser.pseudo.id", customerKey.ToString());

        return new CostReply(response.Text, cost);
    }

    private static double Estimate(UsageDetails? usage)
    {
        return Math.Round(((usage?.InputTokenCount ?? 0) * InputPrice) + ((usage?.OutputTokenCount ?? 0) * OutputPrice), 1);
    }
}

public enum Feature { OrderStatus, FlowerAdvice }

public record CostReply(string Answer, double EstimatedCostMicrodollars);

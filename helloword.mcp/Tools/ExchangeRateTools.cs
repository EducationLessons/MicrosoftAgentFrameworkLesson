using ModelContextProtocol.Server;
using System.ComponentModel;

internal class ExchangeRateTools
{
    [McpServerTool]
    [Description("Returns a simulated USD to TRY (Turkish Lira) exchange rate.")]
    public string GetUsdToTryRate()
    {
        // Base rate is read from an environment variable so it can be updated without code changes.
        var baseRateStr = Environment.GetEnvironmentVariable("USD_TRY_BASE_RATE");
        if (!decimal.TryParse(baseRateStr, out var baseRate))
        {
            baseRate = 38.50m;
        }

        // Simulate a small daily fluctuation of ±1%
        var fluctuation = (decimal)(Random.Shared.NextDouble() * 2.0 - 1.0) / 100m;
        var currentRate = baseRate * (1 + fluctuation);

        return $"1 USD = {currentRate:F2} TRY (simulated, base rate: {baseRate:F2})";
    }
}

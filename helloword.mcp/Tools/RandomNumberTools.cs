using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>
internal class RandomNumberTools
{
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        return Random.Shared.Next(min, max);
    }

    [McpServerTool]
    [Description("Returns a simulated USD to TRY (Turkish Lira) exchange rate.")]
    public string GetUsdToTryRate()
    {
        //how much is 1 dolar in turkish lira  use get_usd_to_try_rate tool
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

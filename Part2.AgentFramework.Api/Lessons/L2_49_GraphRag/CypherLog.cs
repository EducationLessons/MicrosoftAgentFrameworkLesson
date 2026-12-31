// Neo4j driver'ının çalıştırdığı Cypher sorgularını uygulamanın log'una yazar. Böylece sorgu, isteğin trace'inde görünür.

using System.Globalization;

namespace Part2.AgentFramework.Api.Lessons.L2_49_GraphRag;

internal sealed partial class CypherLog(ILogger<CypherLog> logger) : Neo4j.Driver.ILogger
{
    public void Debug(string message, params object[] args)
    {
        // Driver, sunucuya giden her mesajı debug seviyesinde yazar. Sorgu taşıyan mesaj "RUN" ile başlar.
        string text = Format(message, args);
        int start = text.IndexOf("RUN `", StringComparison.Ordinal);
        int end = text.LastIndexOf("`, [", StringComparison.Ordinal);

        if (start >= 0 && end > start)
        {
            // Sorgudan sonra parametreler gelir. İçlerinde 1536 sayılık vektör olduğu için log'a yazılmazlar.
            LogCypher(text[(start + 5)..end]);
        }
    }

    public void Error(Exception cause, string message, params object[] args) => LogError(cause, Format(message, args));

    public void Warn(Exception cause, string message, params object[] args) => LogWarning(cause, Format(message, args));

    public void Info(string message, params object[] args)
    {
    }

    public void Trace(string message, params object[] args)
    {
    }

    public bool IsDebugEnabled() => true;

    public bool IsTraceEnabled() => false;

    private static string Format(string message, object[] args)
    {
        return args.Length == 0 ? message : string.Format(CultureInfo.InvariantCulture, message, args);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Cypher: {Cypher}")]
    private partial void LogCypher(string cypher);

    [LoggerMessage(Level = LogLevel.Error, Message = "Neo4j: {Message}")]
    private partial void LogError(Exception cause, string message);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Neo4j: {Message}")]
    private partial void LogWarning(Exception cause, string message);
}

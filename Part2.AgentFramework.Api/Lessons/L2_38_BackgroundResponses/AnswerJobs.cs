// Başlatılan cevapları HTTP istekleri arasında saklar. 02 ve 03 kullanır.

using System.Collections.Concurrent;
using System.Text.Json;

namespace Part2.AgentFramework.Api.Lessons.L2_38_BackgroundResponses;

internal sealed class AnswerJobs
{
    // Örnek basit kalsın diye bellekte. Gerçek bir API, işler yeniden başlatmada kaybolmasın diye veritabanı kullanır.
    private readonly ConcurrentDictionary<string, AnswerJob> _jobs = new();

    public void Save(string jobId, AnswerJob job)
    {
        _jobs[jobId] = job;
    }

    public AnswerJob? Find(string jobId)
    {
        return _jobs.GetValueOrDefault(jobId);
    }
}

// Yalnızca düz veri, bu yüzden her yerde saklanabilir. Cevap tamamlanınca Token null olur.
internal sealed record AnswerJob(DateTimeOffset StartedAt, TimeSpan TimeLimit, JsonElement Session, byte[]? Token, string? Answer);

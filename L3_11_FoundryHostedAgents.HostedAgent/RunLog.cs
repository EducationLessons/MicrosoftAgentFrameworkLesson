// Agent'ın tool'u: aynı koşuyu hem bir dosyada hem bellekte tutar. Yeniden başlatınca yalnızca dosya kalır.

using System.ComponentModel;
using System.Globalization;

namespace L3_11_FoundryHostedAgents.HostedAgent;

internal static class RunLog
{
    // Foundry, home klasörünü session ile birlikte saklar. Bu bilgisayarda ise herkes için tek bir dosyadır.
    private readonly static string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "running-coach", "runs.txt");

    // Bu sayı yalnızca process çalıştığı sürece yaşar.
    private static int _runsInMemory;

    [Description("Bir koşuyu kaydeder ve kayıtlı koşuların sayısını döndürür.")]
    public async static Task<RunCount> SaveAsync([Description("Kilometre")] double kilometers, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        await File.AppendAllLinesAsync(FilePath, [kilometers.ToString(CultureInfo.InvariantCulture)], cancellationToken);
        string[] runsInFile = await File.ReadAllLinesAsync(FilePath, cancellationToken);

        return new RunCount(runsInFile.Length, Interlocked.Increment(ref _runsInMemory));
    }
}

internal sealed record RunCount(int RunsInFile, int RunsInMemory);

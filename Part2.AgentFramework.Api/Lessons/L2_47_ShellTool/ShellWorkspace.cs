// Dersin çalışma klasörünü ve örnek dosyalarını oluşturur; shell'in ayarlarını tek yerde tutar.

using Microsoft.Agents.AI.Tools.Shell;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

internal sealed class ShellWorkspace
{
    public ShellWorkspace(string root)
    {
        Folder = Path.Combine(root, "workspace");
        string outside = Path.Combine(root, "outside");
        Directory.CreateDirectory(Folder);
        Directory.CreateDirectory(outside);

        File.WriteAllText(Path.Combine(Folder, "notlar.txt"), "Toplantı notları\n- Bütçe görüşmesi cuma günü\n- Sürüm 2.1 gelecek hafta yayınlanacak\n");
        File.WriteAllText(Path.Combine(Folder, "fiyatlar.csv"), "ürün,fiyat\nklavye,40\nfare,15\nmonitör,220\n");
        File.WriteAllLines(Path.Combine(Folder, "buyuk.log"), Enumerable.Range(1, 2000).Select(line => $"log dosyasının {line:0000}. satırı"));

        // Çalışma klasörünün DIŞINDA duran, uydurma bir dosya. Shell'in ona ulaşıp ulaşamadığını test ederiz.
        File.WriteAllText(Path.Combine(outside, "ozel-not.txt"), "Bu dosya çalışma klasörünün dışındadır.\n");
    }

    // Komutların başladığı klasör.
    public string Folder { get; }

    // Allow list: yalnızca ls ve tek, sade argümanlı cat. Başka her komut çalışmadan reddedilir.
    private readonly static ShellPolicy ReadOnlyPolicy = new(allowList: [@"^ls(\s|$)", @"^cat\s[^|;&]+$"]);

    // Agent'ın shell'i için ayarlar. Her satır bir sınırdır; hiçbiri sandbox değildir.
    public LocalShellExecutorOptions CreateOptions()
    {
        return new LocalShellExecutorOptions
        {
            Mode = ShellMode.Stateless,
            WorkingDirectory = Folder,
            Policy = ReadOnlyPolicy,
            Timeout = TimeSpan.FromSeconds(10),
            MaxOutputBytes = 4096,
            // API'nin ortam değişkenleri (API anahtarı da) shell'e geçmez.
            CleanEnvironment = true
        };
    }
}

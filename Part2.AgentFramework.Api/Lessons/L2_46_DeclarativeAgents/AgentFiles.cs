// Bu dersin YAML dosyalarını ders klasöründen okur.

namespace Part2.AgentFramework.Api.Lessons.L2_46_DeclarativeAgents;

internal static class AgentFiles
{
    // Dosya her çağrıda diskten okunur. Böylece değişen dosya, uygulama yeniden başlamadan geçerli olur.
    public static Task<string> ReadAsync(IHostEnvironment environment, string fileName, CancellationToken cancellationToken)
    {
        string path = Path.Combine(environment.ContentRootPath, "Lessons", "L2_46_DeclarativeAgents", fileName);

        return File.ReadAllTextAsync(path, cancellationToken);
    }
}

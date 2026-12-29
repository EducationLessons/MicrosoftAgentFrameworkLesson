// Örneklerde kullanılan kahve makinesi kılavuzunun dosyasını bulur.

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;

public static class SampleDocument
{
    public static FileInfo GetFile(IHostEnvironment environment)
    {
        return new FileInfo(Path.Combine(environment.ContentRootPath, "Lessons", "L1_20_DocumentIngestion", "coffee-machine.md"));
    }
}

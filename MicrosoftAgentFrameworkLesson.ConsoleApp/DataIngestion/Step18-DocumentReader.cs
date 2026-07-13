using Microsoft.Extensions.DataIngestion;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step18: IngestionDocument ve IngestionDocumentReader
    // Microsoft.Extensions.DataIngestion kutuphanesinin temeli IngestionDocument tipidir.
    // Her dosya formati (PDF, Word, Markdown, resim...) bu ortak formata donusturulur.
    // IngestionDocument, LLM'ler Markdown ile en iyi calistigi icin Markdown-merkezlidir.
    //
    // IngestionDocumentReader soyutlamasi dokumanlari farkli kaynaklardan okur.
    // Hazir reader'lar: MarkdownReader (Markdig), MarkItDownReader (MarkItDown).
    // Gelecekte LlamaParse ve Azure Document Intelligence reader'lari da eklenecek.
    public static class Step18_DocumentReaderDemo
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("====== Step18: IngestionDocument & Reader ======\n");

            // MarkdownReader, Markdig tabanli olarak .md dosyalarini okur ve
            // birlesik IngestionDocument formatina donusturur.
            IngestionDocumentReader reader = new MarkdownReader();

            var file = new FileInfo(Path.Combine(AppContext.BaseDirectory, "DataIngestion", "data", "sample.md"));

            IngestionDocument document = await reader.ReadAsync(file, identifier: "sample-doc");

            Console.WriteLine($"Dokuman ID: {document.Identifier}");
            Console.WriteLine($"Bolum (section) sayisi: {document.Sections.Count}\n");

            // Dokuman, hiyerarsik elemanlardan olusur: Section > Header/Paragraph/Image/Table...
            foreach (IngestionDocumentElement element in document.EnumerateContent())
            {
                string preview = element.GetMarkdown() is { Length: > 60 } md
                    ? md[..60] + "..."
                    : element.GetMarkdown() ?? string.Empty;

                Console.WriteLine($"[{element.GetType().Name}] {preview.ReplaceLineEndings(" ")}");
            }
        }
    }
}

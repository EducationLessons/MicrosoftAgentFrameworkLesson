// Bir Markdown belgesini okur ve başlık, paragraf gibi öğelerine ayırır.

using Microsoft.Extensions.DataIngestion;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentIngestion.Splitting;

public static class ReadDocument
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/read-document", ReadAsync);
    }

    private async static Task<List<DocumentElement>> ReadAsync(IHostEnvironment environment, CancellationToken cancellationToken)
    {
        // Dosya biçimini okuyucu bilir. Sonraki adımlar Markdown ile değil, IngestionDocument ile çalışır.
        var reader = new MarkdownReader();
        IngestionDocument document = await reader.ReadAsync(SampleDocument.GetFile(environment), cancellationToken);

        // EnumerateContent, başlıkları ve paragrafları dosyadaki sırayla döndürür.
        return
        [
            .. document.EnumerateContent().Select(element => new DocumentElement(
                element.GetType().Name,
                (element as IngestionDocumentHeader)?.Level,
                element.GetMarkdown()))
        ];
    }
}

public record DocumentElement(string Type, int? Level, string Markdown);

using Microsoft.Extensions.DataIngestion;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;

public static class ReadDocument
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/read-document", ReadAsync);
    }

    private static async Task<List<DocumentElement>> ReadAsync(IHostEnvironment environment, CancellationToken cancellationToken)
    {
        // The reader knows the file format. The steps after it work with an IngestionDocument, not with Markdown.
        var reader = new MarkdownReader();
        IngestionDocument document = await reader.ReadAsync(SampleDocument.GetFile(environment), cancellationToken);

        // EnumerateContent returns the headers and paragraphs in the order of the file.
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

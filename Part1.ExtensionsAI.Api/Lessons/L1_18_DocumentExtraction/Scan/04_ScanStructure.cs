// Taranmış bir belgedeki tabloları, satır ve sütunları belli hücreler olarak çıkarır.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DocumentExtraction;
using Microsoft.Extensions.Documents;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_DocumentExtraction.Scan;

public static class ScanStructure
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/scan-structure", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(
        HttpRequest request, [FromKeyedServices("scan-structure")] DocumentExtractionClient extractor, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("application/pdf" or "image/png" or "image/jpeg"))
        {
            return Results.Problem("PDF, PNG ya da JPEG biçiminde bir dosya gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        ExtractionDocument document;
        try
        {
            document = await extractor.ExtractAsync(request.Body, "upload", request.ContentType, cancellationToken: cancellationToken);
        }
        catch (InvalidDataException exception)
        {
            // Model cevap verdi ama JSON'u kuralları bozuyor; örneğin aynı yerde iki hücre var.
            return Results.Problem(exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }

        // Tabloların dışındaki metin hâlâ Markdown'dır; her sayfa için bir öğe.
        string text = string.Join("\n\n", document.EnumerateContent()
            .OfType<ExtractionDocumentTextElement>()
            .Select(element => ((TextContent)element.Content!).Text));

        // Tablo bir ızgaradır. Boş olan ya da birleştirilmiş bir hücrenin kapladığı konum null'dır.
        TableCell[][] tables =
        [
            .. document.EnumerateContent()
                .OfType<ExtractionDocumentTableElement>()
                .Select(table => table.Cells
                    .OfType<ExtractionDocumentTableCell>()
                    .Select(cell => new TableCell(cell.RowIndex, cell.ColumnIndex, cell.RowSpan, cell.ColumnSpan,
                        cell.Role, (cell.Content?.Content as TextContent)?.Text))
                    .ToArray())
        ];

        UsageDetails? usage = (document.RawRepresentation as ChatResponse)?.Usage;

        return Results.Ok(new ScanStructureResponse(text, tables, usage?.InputTokenCount, usage?.OutputTokenCount));
    }
}

public record ScanStructureResponse(string Text, IReadOnlyList<TableCell[]> Tables, long? InputTokens, long? OutputTokens);

public record TableCell(int Row, int Column, int RowSpan, int ColumnSpan, string? Role, string? Text);

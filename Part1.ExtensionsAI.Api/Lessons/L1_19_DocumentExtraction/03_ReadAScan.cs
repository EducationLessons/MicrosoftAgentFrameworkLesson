using Microsoft.Extensions.AI;
using Microsoft.Extensions.DocumentExtraction;
using Microsoft.Extensions.Documents;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentExtraction;

public static class ReadAScan
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-a-scan", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(
        HttpRequest request, [FromKeyedServices("scan-text")] DocumentExtractionClient extractor, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("application/pdf" or "image/png" or "image/jpeg"))
        {
            return Results.Problem("Send a PDF, PNG or JPEG file.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // The same call as for a PDF with text. Only the registered client is different.
        ExtractionDocument document = await extractor.ExtractAsync(
            request.Body, "upload", request.ContentType, cancellationToken: cancellationToken);

        // The whole answer of the model is one text element with Markdown.
        string markdown = string.Concat(document.EnumerateContent()
            .Select(element => element.Content)
            .OfType<TextContent>()
            .Select(content => content.Text));

        // The raw result is the ChatResponse, so the token usage is available.
        UsageDetails? usage = (document.RawRepresentation as ChatResponse)?.Usage;

        return Results.Ok(new ReadAScanResponse(markdown, usage?.InputTokenCount, usage?.OutputTokenCount));
    }
}

public record ReadAScanResponse(string Markdown, long? InputTokens, long? OutputTokens);

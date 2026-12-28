using CommunityToolkit.DocumentExtraction.PdfPig;
using CommunityToolkit.DocumentExtraction.VisionLanguageModel;
using Microsoft.Extensions.AI;
using UglyToad.PdfPig.DocumentLayoutAnalysis.PageSegmenter;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentExtraction;

public static class Lesson
{
    public static void AddLesson119(this WebApplicationBuilder builder)
    {
        // Reads the text that is already in the PDF. Runs in this process, without a model.
        builder.Services.AddKeyedDocumentExtractionClient("pdf-text", _ => new PdfPigDocumentExtractionClient());

        // The same reader, but it splits each page into blocks and marks large text as a heading.
        builder.Services.AddKeyedDocumentExtractionClient("pdf-structure", _ => new PdfPigDocumentExtractionClient(
            // The default of 1.3 joins a heading with the paragraph below it in our file.
            pageSegmenter: new DocstrumBoundingBoxes(new() { BetweenLineMultiplier = 0.7 }),
            roleResolver: block => block.TextLines[0].Words[0].Letters[0].PointSize >= 16 ? "heading" : null));

        // Sends the file to the vision model and gets Markdown back.
        builder.Services.AddKeyedDocumentExtractionClient("scan-text", services =>
            new VisionLanguageModelDocumentExtractionClient(services.GetRequiredService<IChatClient>()));

        // Sends the file to the same model, but asks for pages and table cells as JSON.
        builder.Services.AddKeyedDocumentExtractionClient("scan-structure", services =>
            new VisionLanguageModelDocumentExtractionClient(
                services.GetRequiredService<IChatClient>(),
                new VisionLanguageModelDocumentExtractionClientOptions { UseStructuredOutput = true }));
    }

    public static void MapLesson119(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-19");

        ReadPdfText.Map(lesson);
        PdfStructure.Map(lesson);
        ReadAScan.Map(lesson);
        ScanStructure.Map(lesson);
    }
}

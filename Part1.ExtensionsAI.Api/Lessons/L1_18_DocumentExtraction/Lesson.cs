// Ders 1.18 (PDF ve taramalardan içerik çıkarma): extraction istemcilerini kaydeder, endpoint'leri /1-18 altında toplar.

using CommunityToolkit.DocumentExtraction.PdfPig;
using CommunityToolkit.DocumentExtraction.VisionLanguageModel;
using Microsoft.Extensions.AI;
using Part1.ExtensionsAI.Api.Lessons.L1_18_DocumentExtraction.Pdf;
using Part1.ExtensionsAI.Api.Lessons.L1_18_DocumentExtraction.Scan;
using UglyToad.PdfPig.DocumentLayoutAnalysis.PageSegmenter;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_DocumentExtraction;

public static class Lesson
{
    public static void AddLesson118(this WebApplicationBuilder builder)
    {
        // PDF'te zaten bulunan metni okur. Model olmadan, bu process içinde çalışır.
        builder.Services.AddKeyedDocumentExtractionClient("pdf-text", _ => new PdfPigDocumentExtractionClient());

        // Aynı okuyucu, ama her sayfayı bloklara böler ve büyük metni başlık olarak işaretler.
        builder.Services.AddKeyedDocumentExtractionClient("pdf-structure", _ => new PdfPigDocumentExtractionClient(
            // Varsayılan 1.3 değeri, dosyamızda başlığı altındaki paragrafla birleştirir.
            pageSegmenter: new DocstrumBoundingBoxes(new() { BetweenLineMultiplier = 0.7 }),
            roleResolver: block => block.TextLines[0].Words[0].Letters[0].PointSize >= 16 ? "heading" : null));

        // Dosyayı vision modeline gönderir ve karşılığında Markdown alır.
        builder.Services.AddKeyedDocumentExtractionClient("scan-text", services =>
            new VisionLanguageModelDocumentExtractionClient(services.GetRequiredService<IChatClient>()));

        // Dosyayı aynı modele gönderir ama sayfaları ve tablo hücrelerini JSON olarak ister.
        builder.Services.AddKeyedDocumentExtractionClient("scan-structure", services =>
            new VisionLanguageModelDocumentExtractionClient(
                services.GetRequiredService<IChatClient>(),
                new VisionLanguageModelDocumentExtractionClientOptions { UseStructuredOutput = true }));
    }

    public static void MapLesson118(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-18");

        ReadPdfText.Map(lesson);
        PdfStructure.Map(lesson);
        ReadAScan.Map(lesson);
        ScanStructure.Map(lesson);
    }
}

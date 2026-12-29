// RAG'in yalnızca arama adımını çalıştırır ve soruya en yakın belgeleri listeler.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_RagApplication;

public static class FindDocuments
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/find-documents", FindAsync);
    }

    private async static Task<List<FoundDocument>> FindAsync(string question, VectorStoreCollection<ulong, GymDocument> documents, CancellationToken cancellationToken)
    {
        // Yalnızca arama. Burada chat modeli çağrılmaz.
        return await documents.SearchAsync(question, top: 3, cancellationToken: cancellationToken)
            .Select(result => new FoundDocument(result.Record.Title, result.Score))
            .ToListAsync(cancellationToken);
    }
}

public record FoundDocument(string Title, double? Score);

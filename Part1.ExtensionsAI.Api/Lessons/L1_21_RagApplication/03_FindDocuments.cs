using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;

public static class FindDocuments
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/find-documents", FindAsync);
    }

    private static async Task<List<FoundDocument>> FindAsync(string question, VectorStoreCollection<ulong, GymDocument> documents, CancellationToken cancellationToken)
    {
        // Only a search. The chat model is not called here.
        return await documents.SearchAsync(question, top: 3, cancellationToken: cancellationToken)
            .Select(result => new FoundDocument(result.Record.Title, result.Score))
            .ToListAsync(cancellationToken);
    }
}

public record FoundDocument(string Title, double? Score);

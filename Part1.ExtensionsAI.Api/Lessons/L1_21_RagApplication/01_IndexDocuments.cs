using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;

public static class IndexDocuments
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/index-documents", IndexAsync);
    }

    private static async Task<IndexDocumentsResponse> IndexAsync(VectorStoreCollection<ulong, GymDocument> documents, CancellationToken cancellationToken)
    {
        await documents.EnsureCollectionExistsAsync(cancellationToken);

        // The store creates the vectors and saves them with the texts. The same Id replaces the old document.
        await documents.UpsertAsync(SampleDocuments.All, cancellationToken);

        return new IndexDocumentsResponse(SampleDocuments.All.Length);
    }
}

public record IndexDocumentsResponse(int IndexedDocuments);

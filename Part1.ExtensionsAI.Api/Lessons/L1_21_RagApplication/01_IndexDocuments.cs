// RAG'in hazırlık adımı: spor salonunun belgelerini vektörleriyle birlikte Qdrant'a kaydeder.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;

public static class IndexDocuments
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/index-documents", IndexAsync);
    }

    private async static Task<IndexDocumentsResponse> IndexAsync(VectorStoreCollection<ulong, GymDocument> documents, CancellationToken cancellationToken)
    {
        await documents.EnsureCollectionExistsAsync(cancellationToken);

        // Store vektörleri oluşturur ve metinlerle birlikte kaydeder. Aynı Id eski belgenin yerine geçer.
        await documents.UpsertAsync(SampleDocuments.All, cancellationToken);

        return new IndexDocumentsResponse(SampleDocuments.All.Length);
    }
}

public record IndexDocumentsResponse(int IndexedDocuments);

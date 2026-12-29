// Aranacak spor salonu belgesinin alanlarını tanımlar.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_RagApplication;

// Vektör veritabanındaki bir belge.
public class GymDocument
{
    [VectorStoreKey]
    public ulong Id { get; init; }

    [VectorStoreData]
    public string Title { get; init; } = "";

    [VectorStoreData]
    public string Text { get; init; } = "";

    // Store bu metni embedding modeline gönderir ve yalnızca vektörü saklar.
    [VectorStoreVector(1536, DistanceFunction = DistanceFunction.CosineSimilarity)]
    public string Embedding => $"{Title}. {Text}";
}

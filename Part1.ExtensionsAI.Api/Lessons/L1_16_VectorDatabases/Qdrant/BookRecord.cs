// Qdrant'taki kitap kaydının anahtar, veri ve vektör alanlarını tanımlar.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases.Qdrant;

// Vektör veritabanındaki bir kayıt.
public class BookRecord
{
    // Qdrant anahtar olarak yalnızca ulong ve Guid kabul eder.
    [VectorStoreKey]
    public ulong Id { get; set; }

    [VectorStoreData]
    public string Title { get; set; } = "";

    // Bu property'ye göre filtreliyoruz. Index bunu hızlı tutar.
    [VectorStoreData(IsIndexed = true)]
    public string Genre { get; set; } = "";

    [VectorStoreData]
    public string Description { get; set; } = "";

    // Store bu metni embedding modeline gönderir ve yalnızca vektörü saklar.
    [VectorStoreVector(1536, DistanceFunction = DistanceFunction.CosineSimilarity, IndexKind = IndexKind.Hnsw)]
    public string Embedding => $"{Title}. {Description}";
}

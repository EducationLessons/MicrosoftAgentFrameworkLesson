// Vektör veritabanındaki bir belge chunk'ının alanlarını tanımlar.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentIngestion.Ingestion;

// VectorStoreWriter'ın kaydettiklerini okur. Depolama adlarını writer seçer.
public class GuideChunk
{
    public const string Collection = "coffee-machine-guide";

    [VectorStoreKey(StorageName = "key")]
    public Guid Key { get; set; }

    [VectorStoreData(StorageName = "content")]
    public string Content { get; set; } = "";

    // Bu alanı KeywordEnricher ekler.
    [VectorStoreData(StorageName = "keywords")]
    public string[]? Keywords { get; set; }

    [VectorStoreVector(1536, StorageName = "embedding")]
    public string Embedding => Content;
}

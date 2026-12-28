using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;

// Reads what VectorStoreWriter saved. The writer chooses the storage names.
public class GuideChunk
{
    public const string Collection = "coffee-machine-guide";

    [VectorStoreKey(StorageName = "key")]
    public Guid Key { get; set; }

    [VectorStoreData(StorageName = "content")]
    public string Content { get; set; } = "";

    // The KeywordEnricher adds this field.
    [VectorStoreData(StorageName = "keywords")]
    public string[]? Keywords { get; set; }

    [VectorStoreVector(1536, StorageName = "embedding")]
    public string Embedding => Content;
}

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;

// One record in the vector database.
public class BookRecord
{
    // Qdrant accepts only ulong and Guid as key.
    [VectorStoreKey]
    public ulong Id { get; set; }

    [VectorStoreData]
    public string Title { get; set; } = "";

    // We filter by this property. An index keeps that fast.
    [VectorStoreData(IsIndexed = true)]
    public string Genre { get; set; } = "";

    [VectorStoreData]
    public string Description { get; set; } = "";

    // The store sends this text to the embedding model and saves only the vector.
    [VectorStoreVector(1536, DistanceFunction = DistanceFunction.CosineSimilarity, IndexKind = IndexKind.Hnsw)]
    public string Embedding => $"{Title}. {Description}";
}

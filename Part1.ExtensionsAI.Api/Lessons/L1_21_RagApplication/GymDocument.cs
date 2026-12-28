using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;

// One document in the vector database.
public class GymDocument
{
    [VectorStoreKey]
    public ulong Id { get; init; }

    [VectorStoreData]
    public string Title { get; init; } = "";

    [VectorStoreData]
    public string Text { get; init; } = "";

    // The store sends this text to the embedding model and saves only the vector.
    [VectorStoreVector(1536, DistanceFunction = DistanceFunction.CosineSimilarity)]
    public string Embedding => $"{Title}. {Text}";
}

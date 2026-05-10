using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;

namespace SqlServerVectorSearch.Sample.Services;

public class EmbeddingService : IDisposable
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _generator;

    public EmbeddingService(string endpoint, string apiKey, string deploymentName)
    {
        var azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));

        _generator = azureClient
            .GetEmbeddingClient(deploymentName)
            .AsIEmbeddingGenerator();
    }

    public async Task<ReadOnlyMemory<float>> GenerateAsync(string text, CancellationToken ct = default)
    {
        var embedding = await _generator.GenerateAsync(text, cancellationToken: ct);
        return embedding.Vector;
    }

    public void Dispose()
    {
        (_generator as IDisposable)?.Dispose();
        GC.SuppressFinalize(this);
    }
}

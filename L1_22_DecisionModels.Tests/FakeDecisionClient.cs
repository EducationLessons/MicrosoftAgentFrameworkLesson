using Microsoft.Extensions.AI;

namespace L1_22_DecisionModels.Tests;

// Testin verdiği cevapları döndürür. Model yok, ağ yok.
public sealed class FakeDecisionClient(params DecisionAnswer[] answers) : IDecisionClient
{
    public Task<DecisionResponse> GetDecisionAsync(
        DecisionRequest request, DecisionOptions? options = null, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new DecisionResponse([.. answers]));
    }

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
        // Temizlenecek bir şey yok.
    }
}

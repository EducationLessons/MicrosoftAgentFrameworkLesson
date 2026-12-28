using Microsoft.Extensions.AI;

namespace L1_23_DecisionModels.Tests;

// Returns the answers that the test gives it. No model, no network.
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
        // Nothing to clean up.
    }
}

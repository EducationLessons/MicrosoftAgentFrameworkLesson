// Beslenme tercihini her çalıştırmadan sonra öğrenen, sonraki çalıştırmadan önce ekleyen provider.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_19_ContextProviders;

internal sealed class DietMemory(IChatClient chatClient) : AIContextProvider
{
    // Yalnızca session'daki değeri okuyup yazan bir yardımcı. Kullanıcı verisini kendisi tutmaz.
    private readonly ProviderSessionState<DietState> _state = new(_ => new DietState(null), nameof(DietMemory));

    public string? GetDiet(AgentSession session) => _state.GetOrInitializeState(session).Diet;

    // Çalıştırmadan önce: bu session için bilineni ekler.
    protected override ValueTask<AIContext> ProvideAIContextAsync(InvokingContext context, CancellationToken cancellationToken = default)
    {
        string? diet = _state.GetOrInitializeState(context.Session).Diet;

        return ValueTask.FromResult(new AIContext
        {
            Instructions = diet is null ? null : $"Kullanıcının beslenme tercihi: {diet}. Yalnızca buna uyan yemekler öner."
        });
    }

    // Başarılı bir çalıştırmadan sonra: kullanıcının mesajından öğrenir. Bu ek bir model çağrısıdır.
    protected override async ValueTask StoreAIContextAsync(InvokedContext context, CancellationToken cancellationToken = default)
    {
        ChatResponse<DietState> response = await chatClient.GetResponseAsync<DietState>(
            [
                new ChatMessage(ChatRole.System, "Kullanıcının söylediği beslenme tercihini birkaç kelimeyle döndür. Bir tercih söylemediyse null döndür."),
                .. context.RequestMessages
            ],
            cancellationToken: cancellationToken);

        if (response.TryGetResult(out DietState? learned) && !string.IsNullOrWhiteSpace(learned.Diet))
        {
            _state.SaveState(context.Session, learned);
        }
    }
}

internal sealed record DietState(string? Diet);

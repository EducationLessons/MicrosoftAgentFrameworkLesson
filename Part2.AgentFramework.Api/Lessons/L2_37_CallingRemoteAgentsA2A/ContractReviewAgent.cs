// Uzak agent'ı agent card'ı ile bulur ve bir AIAgent'a çevirir.

using A2A;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.A2A;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_37_CallingRemoteAgentsA2A;

// HttpClient, IHttpClientFactory'den gelir; bu yüzden service discovery kullanabilir.
public class ContractReviewAgent(HttpClient httpClient)
{
    // "legal-agent", AppHost'taki kaynağın adıdır. Gerçek adresi service discovery bulur.
    private readonly static Uri Address = new("http://legal-agent");

    // Agent'ın çağırabileceği tek makineler. Card başka bir uygulamadan gelir, bu yüzden içindeki adreslere güvenmeyiz.
    private readonly static string[] AllowedHosts = ["localhost"];

    // Düz http yalnızca yerel geliştirme içindir. Bu seçenek deneyseldir; pragma olmadan derleme MAAI001 hatasıyla durur.
#pragma warning disable MAAI001
    private readonly static A2AAgentOptions Options = new() { AllowAgentCardHostsInsecureHttp = true };
#pragma warning restore MAAI001

    // /.well-known/agent-card.json dosyasını okur.
    public Task<AgentCard> GetCardAsync(CancellationToken cancellationToken)
    {
        return new A2ACardResolver(Address, httpClient).GetAgentCardAsync(cancellationToken);
    }

    public async Task<AIAgent> ConnectAsync(CancellationToken cancellationToken)
    {
        AgentCard card = await GetCardAsync(cancellationToken);

        return card.AsAIAgent(AllowedHosts, Options).WithTelemetry();
    }
}

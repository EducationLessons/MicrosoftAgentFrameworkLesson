// Agent card: agent kendini diğer uygulamalara böyle tanıtır.

using A2A;

namespace L2_37_CallingRemoteAgentsA2A.RemoteAgent;

internal static class ContractReviewCard
{
    public static AgentCard Create(string agentUrl) => new()
    {
        Name = "ContractReview",
        Description = "Sözleşme şartlarını hukuk ekibinin kurallarına göre inceler.",
        Version = "1.0",
        Capabilities = new AgentCapabilities { Streaming = true },
        DefaultInputModes = ["text/plain"],
        DefaultOutputModes = ["text/plain"],
        Skills =
        [
            new AgentSkill
            {
                Id = "check-term",
                Name = "Sözleşme şartı kontrolü",
                Description = "Bir yenileme, sorumluluk ya da ödeme şartının kabul edilip edilmediğini söyler.",
                Tags = ["sözleşme"]
            }
        ],
        SupportedInterfaces =
        [
            new AgentInterface
            {
                Url = agentUrl,
                ProtocolBinding = ProtocolBindingNames.HttpJson,
                ProtocolVersion = "1.0"
            }
        ]
    };
}

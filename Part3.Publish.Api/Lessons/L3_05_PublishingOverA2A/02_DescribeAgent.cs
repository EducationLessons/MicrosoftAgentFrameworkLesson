// Agent card'ı yayınlar. Diğer ekipler agent'ı bununla bulur ve işlerine yarayıp yaramadığına bununla karar verir.

using A2A;
using A2A.AspNetCore;

namespace Part3.Publish.Api.Lessons.L3_05_PublishingOverA2A;

public static class DescribeAgent
{
    public static void Map(WebApplication app, string publicUrl)
    {
        // Yol verilmezse card /.well-known/agent-card.json adresindedir. Her A2A client'ı önce buraya bakar.
        app.MapWellKnownAgentCard(CreateCard(publicUrl + PublishAgent.Path));
    }

    private static AgentCard CreateCard(string agentUrl) => new()
    {
        Name = "DeliveryHelp",
        Description = "İnternet mağazasının teslimat süresi, ücreti ve ülkeleri hakkındaki soruları cevaplar. Tek tek siparişleri bilmez.",
        Version = "1.0.0",
        Provider = new AgentProvider { Organization = "Kargo ekibi", Url = "https://shipping.example.com" },
        Capabilities = new AgentCapabilities { Streaming = true },
        DefaultInputModes = ["text/plain"],
        DefaultOutputModes = ["text/plain"],
        Skills =
        [
            new AgentSkill
            {
                Id = "delivery-options",
                Name = "Teslimat süresi ve ücreti",
                Description = "Standart ve hızlı teslimatın ne kadar sürdüğünü ve kaç para tuttuğunu söyler.",
                Tags = ["teslimat", "kargo ücreti"],
                Examples = ["Hızlı teslimat kaç para?", "Cuma 16:00'da hızlı teslimatla sipariş verirsem ne zaman yola çıkar?"]
            },
            new AgentSkill
            {
                Id = "delivery-countries",
                Name = "Teslimat ülkeleri",
                Description = "Bir ülkeye teslimat yapılıp yapılmadığını söyler.",
                Tags = ["teslimat", "ülkeler"],
                Examples = ["Avusturya'ya teslimat yapıyor musunuz?"]
            }
        ],
        // İlk adres tercih edilendir. İkisi de aynı agent'a gider.
        SupportedInterfaces =
        [
            new AgentInterface { Url = agentUrl, ProtocolBinding = ProtocolBindingNames.HttpJson, ProtocolVersion = "1.0" },
            new AgentInterface { Url = agentUrl, ProtocolBinding = ProtocolBindingNames.JsonRpc, ProtocolVersion = "1.0" }
        ]
    };
}

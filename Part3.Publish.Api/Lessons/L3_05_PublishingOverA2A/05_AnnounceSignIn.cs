// İkinci agent'ın card'ı. Çağıranların token'a ihtiyacı olduğunu söyler, ama burada token'ı kontrol eden bir şey yoktur.

using A2A;
using A2A.AspNetCore;

namespace Part3.Publish.Api.Lessons.L3_05_PublishingOverA2A;

public static class AnnounceSignIn
{
    public static void Map(WebApplication app, string publicUrl)
    {
        // Standart adres dolu. Bu card, agent'ın yolunun altında kendi adresini alır.
        app.MapWellKnownAgentCard(CreateCard(publicUrl + KeepConversation.Path), KeepConversation.Path);
    }

    private static AgentCard CreateCard(string agentUrl) => new()
    {
        Name = "ReturnHelp",
        Description = "Bir müşterinin ürünü iade edip edemeyeceğini söyler. Bilgi eksikse soru sorar.",
        Version = "1.0.0",
        Capabilities = new AgentCapabilities { Streaming = true },
        DefaultInputModes = ["text/plain"],
        DefaultOutputModes = ["text/plain"],
        Skills =
        [
            new AgentSkill
            {
                Id = "check-return",
                Name = "İade kontrolü",
                Description = "Bir ürünün iade edilip edilemeyeceğini söyler. Ürünü ve teslimattan bu yana geçen günü bilmesi gerekir.",
                Tags = ["iade"],
                Examples = ["Müşteri, açılmamış bir kulaklığı 10 gün sonra iade edebilir mi?"]
            }
        ],
        SupportedInterfaces =
        [
            new AgentInterface { Url = agentUrl, ProtocolBinding = ProtocolBindingNames.HttpJson, ProtocolVersion = "1.0" }
        ],
        // Girişin türü. Buraya asla bir token ya da key yazmayın.
        SecuritySchemes = new Dictionary<string, SecurityScheme>
        {
            ["companyToken"] = new()
            {
                HttpAuthSecurityScheme = new HttpAuthSecurityScheme { Scheme = "Bearer", BearerFormat = "JWT" }
            }
        },
        // Çağıranlar bu yöntemi kullanmalıdır. Boş liste, özel bir scope gerekmediği anlamına gelir.
        SecurityRequirements =
        [
            new SecurityRequirement { Schemes = new Dictionary<string, StringList> { ["companyToken"] = new() { List = [] } } }
        ]
    };
}

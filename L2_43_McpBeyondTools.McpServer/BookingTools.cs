// Eksik bir bilgiyi tool çağrısı sırasında kullanıcıya soran (elicitation) tool'u tanımlar.

using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace L2_43_McpBeyondTools.McpServer;

internal sealed class BookingTools(Rooms rooms)
{
    // RequestContext parametresini SDK verir; model onu görmez.
    [McpServerTool]
    [Description("Bugün için bir toplantı odası ayırır.")]
    public string BookRoom(
        RequestContext<CallToolRequestParams> context,
        [Description("Oda adı: Göl, Orman ya da Liman")] string room,
        [Description("Başlangıç saati, 0 ile 23 arası")] int hour)
    {
        if (rooms.Find(room) is not { } found)
        {
            return $"'{room}' adında bir oda yok.";
        }

        if (!rooms.IsFree(found, hour))
        {
            return $"{found.Name} odası saat {hour}:00 için dolu.";
        }

        // İkinci çağrı: client, kullanıcının cevabını aynı tool çağrısına ekleyip yeniden gönderdi.
        if (context.Params.InputResponses?.TryGetValue("organizer", out InputResponse? response) is true)
        {
            ElicitResult? answer = response.Deserialize(InputResponse.ElicitResultJsonTypeInfo);
            if (answer is not { IsAccepted: true, Content: not null } || !answer.Content.TryGetValue("name", out var name))
            {
                return "Oda ayrılmadı: kullanıcı adını vermedi.";
            }

            rooms.Book(found, hour);
            return $"{found.Name} odası saat {hour}:00 için {name.GetString()} adına ayrıldı.";
        }

        if (!context.Server.IsMrtrSupported)
        {
            return "Oda ayrılmadı: bu client kullanıcıya soru sormayı desteklemiyor.";
        }

        // İlk çağrı: sonuç döndürmek yerine kullanıcıya bir soru gönderilir. Soru küçük bir form şemasıyla tanımlanır.
        throw new InputRequiredException(
            new Dictionary<string, InputRequest>
            {
                ["organizer"] = InputRequest.ForElicitation(new ElicitRequestParams
                {
                    Message = $"{found.Name} odası kimin adına ayrılsın?",
                    RequestedSchema = new()
                    {
                        Properties = { ["name"] = new ElicitRequestParams.StringSchema { Description = "Ad ve soyad" } }
                    }
                })
            },
            requestState: "asked-organizer");
    }
}

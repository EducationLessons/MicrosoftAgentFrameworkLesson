// MCP sunucusunun sunduğu prompt'u tanımlar: hazır ve parametreli bir istek metni.

using System.ComponentModel;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace L2_43_McpBeyondTools.McpServer;

// Prompt'u kullanıcı ya da client uygulaması seçer. Sunucu yalnızca mesajları hazırlar, modeli çağırmaz.
[McpServerPromptType]
internal sealed class RoomPrompts(Rooms rooms)
{
    // Client bu prompt'u "plan_meeting" adıyla görür. Parametreler prompt'un argümanları olur.
    [McpServerPrompt]
    [Description("Bir toplantı için uygun odayı seçtiren istek metni.")]
    public ChatMessage PlanMeeting(
        [Description("Toplantının konusu")] string topic,
        [Description("Kaç kişinin katılacağı")] int people)
    {
        string catalog = string.Join('\n', rooms.All.Select(room => $"- {room.Name}: {room.Seats} koltuk. {room.Rules}"));

        return new ChatMessage(ChatRole.User,
            $"""
            {people} kişilik "{topic}" toplantısı için aşağıdaki odalardan en uygun olanı seç.
            Önce oda adını yaz, sonra tek cümleyle nedenini açıkla. Odanın bir kuralı bu toplantıyı etkiliyorsa onu da belirt.

            {catalog}
            """);
    }
}

// Oda rezervasyonu için insan onayı gerektiren agent'ı ve tool'larını tanımlar.

using System.Collections.Concurrent;
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

internal static class RoomAgent
{
    // Bellekte duran, gerçek olmayan bir rezervasyon sistemi. Değer, odanın boş olup olmadığını söyler.
    private readonly static ConcurrentDictionary<string, bool> Rooms =
        new(StringComparer.OrdinalIgnoreCase) { ["Mavi"] = true, ["Yeşil"] = true, ["Kırmızı"] = true };

    public static AIAgent Create(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "RoomHelper",
                instructions: "Toplantı odaları konusunda yardım et. Tool'ları kullan ve tek bir kısa cümleyle cevap ver. "
                    + "Kullanıcı rezervasyon istediğinde doğrudan BookRoom'u çağır. Uygulama onayı bir kişiden ister.",
                tools:
                [
                    AIFunctionFactory.Create(ListFreeRooms),
                    new ApprovalRequiredAIFunction(AIFunctionFactory.Create(BookRoom))
                ])
            .WithTelemetry();
    }

    [Description("Boş olan toplantı odalarını listeler.")]
    public static string[] ListFreeRooms()
    {
        return [.. Rooms.Where(room => room.Value).Select(room => room.Key).Order()];
    }

    [Description("Bir toplantı odasını rezerve eder.")]
    private static string BookRoom([Description("Yalnızca ad, örneğin Mavi.")] string room)
    {
        // Değeri true'dan false'a çevirir, ama yalnızca oda varsa ve boşsa.
        return Rooms.TryUpdate(room, false, true) ? $"{room} odası rezerve edildi." : $"{room} odası uygun değil.";
    }
}

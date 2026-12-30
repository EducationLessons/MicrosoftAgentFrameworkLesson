// Dersin iki uzman agent'ını ve onların kendi tool'larını tanımlar.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_13_AgentAsTool;

internal static class Specialists
{
    // Ad ve açıklama önemlidir: ana agent'ın modeli, tool olarak yalnızca bunları görür.
    public static AIAgent CreateRoomAgent(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "RoomAgent",
                description: "Bugün boş olan toplantı odalarını bulur. Kişi sayısını ve başlangıç saatini ister.",
                instructions: "Toplantı odası bul. Yalnızca tool'un döndürdüğü bilgileri kullan. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(FindFreeRooms)])
            .WithTelemetry();
    }

    public static AIAgent CreateCateringAgent(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "CateringAgent",
                description: "Toplantılar için yiyecek önerir ve fiyatını hesaplar. Kişi sayısını ve özel istekleri ister.",
                instructions: "Menüden yiyecek öner ve toplam fiyatı söyle. Yalnızca tool'un döndürdüğü bilgileri kullan. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(GetMenu)])
            .WithTelemetry();
    }

    [Description("Bugün verilen saatte boş olan ve yeterli koltuğu bulunan odaları döndürür.")]
    public static string[] FindFreeRooms(
        [Description("Kaç kişinin oturacağı")] int people,
        [Description("Başlangıç saati, 0 ile 23 arası")] int hour)
    {
        // Bugün Orman 10:00'da, Göl ise 14:00'te dolu.
        (string Name, int Seats, int BookedHour)[] rooms = [("Göl", 4, 14), ("Orman", 8, 10), ("Liman", 12, -1)];

        return [.. rooms.Where(room => room.Seats >= people && room.BookedHour != hour).Select(room => room.Name)];
    }

    [Description("Menüyü kişi başı fiyatlarla döndürür.")]
    private static string[] GetMenu() => ["Tavuklu sandviç: 9 euro", "Sebzeli wrap (vejetaryen): 8 euro", "Meyve tabağı (vegan): 5 euro"];
}

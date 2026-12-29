// Sohbet geçmişinde saklanan mesajları, tool istekleri ve sonuçlarıyla birlikte listeler.

using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Chat;

public static class ReadTheHistory
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/gym-chats/{id}/messages", Read);
    }

    private static string[] Read(string id)
    {
        // Sonraki sorunun modele yeniden göndereceği mesajlar bunlardır.
        return
        [
            .. from message in GymChats.Load(id)
               from content in message.Contents
               where content is not TextContent { Text: "" }
               select $"{message.Role}: {Describe(content)}"
        ];
    }

    private static string Describe(AIContent content)
    {
        return content switch
        {
            FunctionCallContent call => $"call {call.Name} {JsonSerializer.Serialize(call.Arguments)}",
            FunctionResultContent result => $"result {JsonSerializer.Serialize(result.Result)}",
            TextContent text => text.Text,
            _ => content.GetType().Name
        };
    }
}

using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class ReadTheHistory
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/gym-chats/{id}/messages", Read);
    }

    private static string[] Read(string id)
    {
        // These are the messages that the next question sends to the model again.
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

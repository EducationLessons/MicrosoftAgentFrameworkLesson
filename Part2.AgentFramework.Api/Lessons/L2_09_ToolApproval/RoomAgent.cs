using System.Collections.Concurrent;
using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

internal static class RoomAgent
{
    // A pretend booking system in memory. The value says whether the room is free.
    private static readonly ConcurrentDictionary<string, bool> Rooms =
        new(StringComparer.OrdinalIgnoreCase) { ["Blue"] = true, ["Green"] = true, ["Red"] = true };

    public static AIAgent Create(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(
                name: "RoomHelper",
                instructions: "Help with meeting rooms. Use the tools and answer in one short sentence. "
                    + "Call BookRoom directly when the user asks for a booking. The application asks a person for approval.",
                tools:
                [
                    AIFunctionFactory.Create(ListFreeRooms),
                    new ApprovalRequiredAIFunction(AIFunctionFactory.Create(BookRoom))
                ])
            .WithTelemetry();
    }

    [Description("Lists the meeting rooms that are free.")]
    public static string[] ListFreeRooms()
    {
        return [.. Rooms.Where(room => room.Value).Select(room => room.Key).Order()];
    }

    [Description("Books a meeting room.")]
    private static string BookRoom([Description("Only the name, for example Blue.")] string room)
    {
        // Changes the value from true to false, but only when the room exists and is free.
        return Rooms.TryUpdate(room, false, true) ? $"Room {room} is booked." : $"Room {room} is not available.";
    }
}

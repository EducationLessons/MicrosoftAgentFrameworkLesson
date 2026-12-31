// MCP sunucusunun tek tool'unu tanımlar ve onu bir UI resource'una bağlar.

// MCP Apps deneyseldir; bu satır olmadan derleme MCPEXP003 hatasıyla durur.
#pragma warning disable MCPEXP003

using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Extensions.Apps;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace L2_45_McpApps.McpServer;

internal sealed class ScheduleTools(RoomSchedules schedules)
{
    // McpAppUi, host'a şunu söyler: bu tool çağrıldığında şu adresteki sayfayı göster.
    [McpServerTool(ReadOnly = true)]
    [McpAppUi(ResourceUri = ScheduleUi.Uri)]
    [Description("Bir toplantı odasının bugünkü programını gösterir: hangi saatler dolu, hangileri boş.")]
    public CallToolResult ShowRoomSchedule([Description("Yalnızca odanın adı: Göl, Orman ya da Liman")] string room)
    {
        int[] bookedHours = schedules.FindBookedHours(room)
            ?? throw new McpException($"'{room}' adında bir oda yok. Odalar: {string.Join(", ", schedules.RoomNames)}.");

        var schedule = new RoomSchedule(
            room,
            schedules.RoomNames,
            [.. RoomSchedules.Hours.Select(hour => new HourSlot(hour, bookedHours.Contains(hour)))]);

        return new CallToolResult
        {
            // Content düz metindir: model ve sayfayı göstermeyen client'lar bunu okur.
            Content = [new TextContentBlock { Text = $"{room} odası bugün şu saatlerde dolu: {string.Join(", ", bookedHours.Select(hour => $"{hour}:00"))}." }],
            // StructuredContent sayfanın çizdiği veridir.
            StructuredContent = JsonSerializer.SerializeToElement(schedule, JsonSerializerOptions.Web)
        };
    }
}

internal sealed record RoomSchedule(string Room, string[] Rooms, HourSlot[] Hours);

internal sealed record HourSlot(int Hour, bool Booked);

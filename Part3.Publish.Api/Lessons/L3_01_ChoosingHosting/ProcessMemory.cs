// Bu process'in bildiği her şey. Process durunca hepsi silinir.

using System.Collections.Concurrent;
using Microsoft.Agents.AI;

namespace Part3.Publish.Api.Lessons.L3_01_ChoosingHosting;

internal static class ProcessMemory
{
    public static ConcurrentDictionary<Guid, AgentSession> Conversations { get; } = new();

    public static ConcurrentDictionary<Guid, TripRequest> TripRequests { get; } = new();
}

public record TripRequest(string City, string Status, long TokensUsed);

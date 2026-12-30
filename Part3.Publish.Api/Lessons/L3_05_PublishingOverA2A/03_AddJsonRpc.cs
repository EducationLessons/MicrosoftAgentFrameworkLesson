// Aynı agent'a JSON-RPC konuşan client'lar için ikinci bir kapı açar.

#pragma warning disable MAAI001

namespace Part3.Publish.Api.Lessons.L3_05_PublishingOverA2A;

public static class AddJsonRpc
{
    public static void Map(WebApplication app)
    {
        // JSON-RPC'de her şey için tek adres vardır. Metodun adı body'dedir.
        app.MapA2AJsonRpc(PublishAgent.AgentName, PublishAgent.Path);
    }
}

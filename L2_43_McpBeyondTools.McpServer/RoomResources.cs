// MCP sunucusunun sunduğu iki resource'u tanımlar: client'ın okuyabildiği veriler.

using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace L2_43_McpBeyondTools.McpServer;

// Resource'u model değil, client uygulaması okur. Bu yüzden tool gibi çağrılmaz, adresiyle (URI) istenir.
[McpServerResourceType]
internal sealed class RoomResources(Rooms rooms)
{
    // Sabit adresli resource: client'ın resource listesinde görünür.
    [McpServerResource(UriTemplate = "rooms://catalog", Name = "Oda kataloğu", MimeType = "text/plain")]
    [Description("Bütün toplantı odaları ve koltuk sayıları.")]
    public string GetCatalog()
    {
        return string.Join('\n', rooms.All.Select(room => $"{room.Name}: {room.Seats} koltuk"));
    }

    // Şablonlu resource: {room} yerine bir oda adı yazılır. Ayrı bir listede, şablon olarak görünür.
    [McpServerResource(UriTemplate = "rooms://{room}/rules", Name = "Oda kuralları", MimeType = "text/plain")]
    [Description("Bir odanın kullanım kuralları.")]
    public string GetRules(string room)
    {
        return rooms.Find(room)?.Rules ?? throw new McpException($"Oda bulunamadı: {room}");
    }
}

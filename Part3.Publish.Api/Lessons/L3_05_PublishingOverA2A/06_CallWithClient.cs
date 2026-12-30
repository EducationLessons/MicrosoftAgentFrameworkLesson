// Diğer ekibi oynar: yalnızca uygulamanın adresini bilir. Gerisini card'dan öğrenir.

using A2A;

namespace Part3.Publish.Api.Lessons.L3_05_PublishingOverA2A;

public static class CallWithClient
{
    public static void Map(WebApplication app, string publicUrl)
    {
        app.MapGet("/3-05/call-with-client", (string question, CancellationToken cancellationToken) =>
            AskAsync(new Uri(publicUrl), question, cancellationToken));
    }

    private async static Task<ClientReply> AskAsync(Uri address, string question, CancellationToken cancellationToken)
    {
        AgentCard card = await new A2ACardResolver(address).GetAgentCardAsync(cancellationToken);

        // Client, adresi ve protokolü card'dan alır.
        IA2AClient client = A2AClientFactory.Create(card);

        var message = new Message
        {
            MessageId = Guid.NewGuid().ToString("N"),
            Role = Role.User,
            Parts = [Part.FromText(question)]
        };
        SendMessageResponse response = await client.SendMessageAsync(new SendMessageRequest { Message = message }, cancellationToken);

        return new ClientReply(card.Name, client.GetType().Name, response.Message?.Parts[0].Text);
    }
}

public record ClientReply(string Agent, string Client, string? Answer);

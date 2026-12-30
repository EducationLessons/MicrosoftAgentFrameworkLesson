// Agent'ı resmi OpenAI .NET kütüphanesiyle çağırır. OpenAI'dan farkı yalnızca adrestir.

using System.ClientModel;
using System.Runtime.CompilerServices;
using OpenAI;
using OpenAI.Chat;

namespace Part3.Publish.Api.Lessons.L3_04_OpenAICompatibleEndpoints;

public static class CallWithLibrary
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/3-04/call-with-library", (string question, CancellationToken cancellationToken) =>
            TypedResults.ServerSentEvents(AskAsync(question, app.Urls, cancellationToken)));
    }

    private async static IAsyncEnumerable<string> AskAsync(string question, ICollection<string> urls, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        // Ders kolay çalışsın diye API kendini çağırır. Gerçekte bu kod başka bir uygulamadadır ve adresi ayarlardan okur.
        string address = urls.First(url => url.StartsWith("http://", StringComparison.Ordinal));

        var client = new ChatClient(
            model: "museum-guide",
            credential: new ApiKeyCredential("not-checked"),
            options: new OpenAIClientOptions { Endpoint = new Uri(address + MuseumGuide.BasePath) });

        await foreach (StreamingChatCompletionUpdate update in client.CompleteChatStreamingAsync([new UserChatMessage(question)], cancellationToken: cancellationToken))
        {
            foreach (ChatMessageContentPart part in update.ContentUpdate)
            {
                yield return part.Text;
            }
        }
    }
}

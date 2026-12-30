// Agent'ın cevabını parça parça gönderir. İlk satır, cevabı hangi pod'un yazdığını söyler.

using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_12_ContainerAppsAndKubernetes;

public static class StreamFromPod
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-from-pod", (string place, IChatClient chatClient, CancellationToken cancellationToken) =>
            new StreamedText(TellAsync(place, chatClient, cancellationToken)));
    }

    private async static IAsyncEnumerable<string> TellAsync(
        string place, IChatClient chatClient, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        AIAgent guide = chatClient.AsAIAgent(
                name: "CityGuide",
                instructions: "Sen bir şehir rehberisin. Verilen yerin hikâyesini yaklaşık 80 kelimeyle anlat. Yalnızca düz metin yaz.")
            .WithTelemetry();

        // Kubernetes'te bir container'ın makine adı, pod'unun adıdır.
        yield return $"[{Environment.MachineName}]\n";

        await foreach (AgentResponseUpdate update in guide.RunStreamingAsync(place, cancellationToken: cancellationToken))
        {
            yield return update.Text;
        }

        yield return "\n[son]\n";
    }
}

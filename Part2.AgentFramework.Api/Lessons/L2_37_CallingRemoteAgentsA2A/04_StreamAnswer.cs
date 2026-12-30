// Cevabı akış olarak okur ve her parçanın ne zaman geldiğini ölçer.

using System.Diagnostics;
using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_37_CallingRemoteAgentsA2A;

public static class StreamAnswer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-answer", StreamAsync);
    }

    private async static Task<List<StreamedPiece>> StreamAsync(string question, ContractReviewAgent contractReview, CancellationToken cancellationToken)
    {
        AIAgent agent = await contractReview.ConnectAsync(cancellationToken);

        var watch = Stopwatch.StartNew();
        List<StreamedPiece> pieces = [];

        // Yerel agent ile aynı döngü. Kaç parça geleceğine uzak taraf karar verir.
        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(question, cancellationToken: cancellationToken))
        {
            pieces.Add(new StreamedPiece(watch.ElapsedMilliseconds, update.Text));
        }

        return pieces;
    }
}

public record StreamedPiece(long Milliseconds, string Text);

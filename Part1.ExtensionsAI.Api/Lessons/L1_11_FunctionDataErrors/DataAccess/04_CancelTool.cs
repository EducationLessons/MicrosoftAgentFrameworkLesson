// Yavaş bir tool'u CancellationToken ve süre sınırıyla durdurur.

using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.DataAccess;

public static class CancelTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cancel-tool", AskAsync).RequireAuthorization();
    }

    private async static Task<IResult> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Çağıran bağlantıyı kestiğinde ve ayrıca sekiz saniye sonra durur.
        using var timeLimit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeLimit.CancelAfter(TimeSpan.FromSeconds(8));

        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(CreateYearReport)] };
        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build();
        var watch = Stopwatch.StartNew();

        try
        {
            ChatResponse response = await toolClient.GetResponseAsync(question, options, timeLimit.Token);
            return Results.Ok(new CancelToolResponse(response.Text));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Results.Problem($"{watch.Elapsed.TotalSeconds:F0} saniye sonra durduruldu.", statusCode: StatusCodes.Status504GatewayTimeout);
        }
    }

    // Kütüphane, cancellationToken'ı GetResponseAsync'e verilen token ile doldurur.
    [Description("Mağazanın yıllık raporunu oluşturur.")]
    private async static Task<string> CreateYearReport(int year, CancellationToken cancellationToken)
    {
        // Yavaş bir işi temsil eder. Token olmasa 30 saniyenin tamamı boyunca çalışırdı.
        await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
        return $"{year} raporu hazır.";
    }
}

public record CancelToolResponse(string Answer);

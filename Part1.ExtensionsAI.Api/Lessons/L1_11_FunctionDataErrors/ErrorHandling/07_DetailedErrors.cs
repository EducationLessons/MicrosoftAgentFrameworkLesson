// IncludeDetailedErrors açıkken modelin exception mesajlarının tamamını aldığını gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.ErrorHandling;

public static class DetailedErrors
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/detailed-errors", AskAsync);
    }

    private async static Task<DetailedErrorsResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Model artık, beklemedikleriniz dahil her exception'ın mesajını alır.
        IChatClient toolClient = chatClient.AsBuilder()
            .UseFunctionInvocation(configure: client => client.IncludeDetailedErrors = true)
            .Build();

        ChatResponse response = await toolClient.GetResponseAsync(question, new ChatOptions { Tools = [.. ParcelTools.All] }, cancellationToken);

        return new DetailedErrorsResponse(ToolSteps.Read(response), response.Text);
    }
}

public record DetailedErrorsResponse(string[] ToolSteps, string Answer);

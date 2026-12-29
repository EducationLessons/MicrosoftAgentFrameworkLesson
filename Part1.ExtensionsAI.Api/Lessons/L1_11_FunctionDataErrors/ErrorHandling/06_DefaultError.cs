// Bir tool hata verdiğinde modelin varsayılan ayarlarla ne öğrendiğini gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.ErrorHandling;

public static class DefaultError
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/default-error", AskAsync);
    }

    private async static Task<DefaultErrorResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Varsayılan ayarlar: model tool'un başarısız olduğunu öğrenir ama nedenini öğrenmez.
        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build();

        ChatResponse response = await toolClient.GetResponseAsync(question, new ChatOptions { Tools = [.. ParcelTools.All] }, cancellationToken);

        return new DefaultErrorResponse(ToolSteps.Read(response), response.Text);
    }
}

public record DefaultErrorResponse(string[] ToolSteps, string Answer);

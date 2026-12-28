using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class DefaultError
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/default-error", AskAsync);
    }

    private static async Task<DefaultErrorResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The default settings: the model learns that the tool failed, but not why.
        IChatClient toolClient = chatClient.AsBuilder().UseFunctionInvocation().Build();

        ChatResponse response = await toolClient.GetResponseAsync(question, new ChatOptions { Tools = [.. ParcelTools.All] }, cancellationToken);

        return new DefaultErrorResponse(ToolSteps.Read(response), response.Text);
    }
}

public record DefaultErrorResponse(string[] ToolSteps, string Answer);

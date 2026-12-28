using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class DetailedErrors
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/detailed-errors", AskAsync);
    }

    private static async Task<DetailedErrorsResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The model now receives the message of every exception, also of those you did not expect.
        IChatClient toolClient = chatClient.AsBuilder()
            .UseFunctionInvocation(configure: client => client.IncludeDetailedErrors = true)
            .Build();

        ChatResponse response = await toolClient.GetResponseAsync(question, new ChatOptions { Tools = [.. ParcelTools.All] }, cancellationToken);

        return new DetailedErrorsResponse(ToolSteps.Read(response), response.Text);
    }
}

public record DetailedErrorsResponse(string[] ToolSteps, string Answer);

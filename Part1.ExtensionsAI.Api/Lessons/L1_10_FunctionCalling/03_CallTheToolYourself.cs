using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class CallTheToolYourself
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/call-the-tool-yourself", AskAsync);
    }

    // This is the normal chat client. It does not run any tool.
    private static async Task<CallTheToolYourselfResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIFunction tool = AIFunctionFactory.Create(BookPriceTool.GetBookPrice);
        var options = new ChatOptions { Tools = [tool] };
        List<ChatMessage> messages = [new(ChatRole.User, question)];

        // 1. Send the question and the description of the tool.
        ChatResponse first = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        messages.AddMessages(first);

        // 2. The model answers with a request. Our code runs the method.
        FunctionCallContent[] calls = [.. first.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>()];
        if (calls.Length == 0)
        {
            return new CallTheToolYourselfResponse(first.FinishReason?.Value, 0, first.Text);
        }

        foreach (FunctionCallContent call in calls)
        {
            object? result = await tool.InvokeAsync(new AIFunctionArguments(call.Arguments), cancellationToken);

            // CallId tells the model which request this result belongs to.
            messages.Add(new ChatMessage(ChatRole.Tool, [new FunctionResultContent(call.CallId, result)]));
        }

        // 3. Send everything again. Now the model can write the answer.
        ChatResponse second = await chatClient.GetResponseAsync(messages, options, cancellationToken);

        return new CallTheToolYourselfResponse(first.FinishReason?.Value, calls.Length, second.Text);
    }
}

public record CallTheToolYourselfResponse(string? FirstFinishReason, int ToolCalls, string Answer);

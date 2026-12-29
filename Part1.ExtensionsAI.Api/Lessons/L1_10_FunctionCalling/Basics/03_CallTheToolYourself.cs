// Tool çağrısı döngüsünü hazır middleware olmadan, adım adım kendi kodumuzla yürütür.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Basics;

public static class CallTheToolYourself
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/call-the-tool-yourself", AskAsync);
    }

    // Bu normal chat client'tır. Hiçbir tool çalıştırmaz.
    private async static Task<CallTheToolYourselfResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIFunction tool = AIFunctionFactory.Create(BookPriceTool.GetBookPrice);
        var options = new ChatOptions { Tools = [tool] };
        List<ChatMessage> messages = [new(ChatRole.User, question)];

        // 1. Soruyu ve tool'un açıklamasını gönder.
        ChatResponse first = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        messages.AddMessages(first);

        // 2. Model bir istekle cevap verir. Metodu bizim kodumuz çalıştırır.
        FunctionCallContent[] calls = [.. first.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>()];
        if (calls.Length == 0)
        {
            return new CallTheToolYourselfResponse(first.FinishReason?.Value, 0, first.Text);
        }

        foreach (FunctionCallContent call in calls)
        {
            object? result = await tool.InvokeAsync(new AIFunctionArguments(call.Arguments), cancellationToken);

            // CallId, modele bu sonucun hangi isteğe ait olduğunu söyler.
            messages.Add(new ChatMessage(ChatRole.Tool, [new FunctionResultContent(call.CallId, result)]));
        }

        // 3. Her şeyi yeniden gönder. Model artık cevabı yazabilir.
        ChatResponse second = await chatClient.GetResponseAsync(messages, options, cancellationToken);

        return new CallTheToolYourselfResponse(first.FinishReason?.Value, calls.Length, second.Text);
    }
}

public record CallTheToolYourselfResponse(string? FirstFinishReason, int ToolCalls, string Answer);

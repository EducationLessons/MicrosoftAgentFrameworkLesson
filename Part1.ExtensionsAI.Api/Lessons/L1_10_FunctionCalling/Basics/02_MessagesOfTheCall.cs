// Bir tool çağrısı sırasında model ile uygulama arasında gidip gelen mesajları ve tool'un şemasını gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Basics;

public static class MessagesOfTheCall
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/messages-of-the-call", AskAsync);
    }

    private async static Task<MessagesOfTheCallResponse> AskAsync(string question, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIFunction tool = AIFunctionFactory.Create(BookPriceTool.GetBookPrice);
        var options = new ChatOptions { Tools = [tool] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        // Yanıt yalnızca cevabı değil, sorudan sonra eklenen her mesajı içerir.
        IEnumerable<string> steps =
            from message in response.Messages
            from content in message.Contents
            select $"{message.Role}: {Describe(content)}";

        return new MessagesOfTheCallResponse(tool.Name, tool.Description, tool.JsonSchema, [.. steps]);
    }

    private static string Describe(AIContent content)
    {
        return content switch
        {
            FunctionCallContent call => $"{call.Name} çağrısını yap, title = {call.Arguments?["title"]}",
            FunctionResultContent result => $"sonuç: {result.Result}",
            TextContent text => text.Text,
            _ => content.GetType().Name
        };
    }
}

public record MessagesOfTheCallResponse(string ToolName, string ToolDescription, object ToolSchema, string[] Steps);

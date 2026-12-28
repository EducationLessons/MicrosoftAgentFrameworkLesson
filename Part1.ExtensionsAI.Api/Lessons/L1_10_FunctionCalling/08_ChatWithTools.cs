using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class ChatWithTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/gym-chats/{id}/messages", Send);
    }

    private static IResult Send(string id, GymMessage message, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        return string.IsNullOrWhiteSpace(message.Text)
            ? Results.Problem("The 'text' field is required.", statusCode: StatusCodes.Status400BadRequest)
            : Results.ServerSentEvents(StreamAsync(id, message.Text, chatClient, cancellationToken));
    }

    private static async IAsyncEnumerable<SseItem<object>> StreamAsync(
        string id,
        string text,
        IChatClient chatClient,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(GymTool.GetClassSchedule)] };
        List<ChatMessage> history = GymChats.Load(id);
        history.Add(new ChatMessage(ChatRole.User, text));

        List<ChatResponseUpdate> updates = [];
        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(history, options, cancellationToken))
        {
            updates.Add(update);
            if (update.Text.Length > 0)
            {
                yield return new SseItem<object>(update.Text, "text");
            }
        }

        // Adds everything: the request for the tool, its result, and the answer.
        ChatResponse response = updates.ToChatResponse();
        history.AddMessages(response);
        GymChats.Save(id, history);

        yield return new SseItem<object>(new GymTurn(ToolRounds.Read(response), response.Usage?.InputTokenCount), "done");
    }
}

public record GymMessage(string? Text);

public record GymTurn(string[] ToolRounds, long? InputTokens);

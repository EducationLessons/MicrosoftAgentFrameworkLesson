using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput;

public static class StreamTheSteps
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-the-steps", (string problem, int? maxOutputTokens, IChatClient chatClient, CancellationToken cancellationToken) =>
            Results.ServerSentEvents(StreamAsync(problem, maxOutputTokens, chatClient, cancellationToken)));
    }

    private static async IAsyncEnumerable<SseItem<object>> StreamAsync(
        string problem, int? maxOutputTokens, IChatClient chatClient, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var options = new ChatOptions
        {
            Instructions = "Write a checklist that helps an office employee with an IT problem.",
            MaxOutputTokens = maxOutputTokens,
            // There is no GetStreamingResponseAsync<T>, so we set the schema ourselves.
            ResponseFormat = ChatResponseFormat.ForJsonSchema<Checklist>(),
            AdditionalProperties = new() { ["strict"] = true }
        };

        var json = new StringBuilder();
        var sentSteps = 0;
        ChatFinishReason? finishReason = null;

        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(problem, options, cancellationToken))
        {
            json.Append(update.Text);
            finishReason ??= update.FinishReason;

            // A step can only be complete after a closing brace.
            if (update.Text.Contains('}'))
            {
                foreach (ChecklistStep step in ReadCompleteSteps(json.ToString()).Skip(sentSteps))
                {
                    sentSteps++;
                    yield return new SseItem<object>(step, "step");
                }
            }
        }

        yield return finishReason == ChatFinishReason.Stop
            ? new SseItem<object>($"{sentSteps} steps", "done")
            : new SseItem<object>($"The checklist is not complete. Finish reason: {finishReason}.", "error");
    }

    // Reads every finished step from {"steps":[{...},{...},{... and ignores the unfinished one at the end.
    private static List<ChecklistStep> ReadCompleteSteps(string json)
    {
        List<ChecklistStep> steps = [];
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json), isFinalBlock: false, state: default);

        while (reader.Read())
        {
            // Depth 2 is an object inside the "steps" array.
            if (reader is { TokenType: JsonTokenType.StartObject, CurrentDepth: 2 })
            {
                if (!JsonElement.TryParseValue(ref reader, out JsonElement? step))
                {
                    break;
                }

                steps.Add(step.Value.Deserialize<ChecklistStep>(AIJsonUtilities.DefaultOptions)!);
            }
        }

        return steps;
    }
}

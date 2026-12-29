// Yapılandırılmış cevabı akış olarak okur ve tamamlanan her adımı beklemeden gönderir.

using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_08_StructuredOutput.ChecklistSamples;

public static class StreamTheSteps
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-the-steps", (string problem, int? maxOutputTokens, IChatClient chatClient, CancellationToken cancellationToken) =>
            Results.ServerSentEvents(StreamAsync(problem, maxOutputTokens, chatClient, cancellationToken)));
    }

    private async static IAsyncEnumerable<SseItem<object>> StreamAsync(
        string problem, int? maxOutputTokens, IChatClient chatClient, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var options = new ChatOptions
        {
            Instructions = "Bir ofis çalışanına BT sorununda yardımcı olacak bir kontrol listesi yaz.",
            MaxOutputTokens = maxOutputTokens,
            // GetStreamingResponseAsync<T> diye bir metot yok, bu yüzden şemayı kendimiz veriyoruz.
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

            // Bir adım ancak kapanan süslü parantezden sonra tamamlanmış olabilir.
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
            : new SseItem<object>($"Kontrol listesi eksik. Bitiş nedeni: {finishReason}.", "error");
    }

    // {"steps":[{...},{...},{... içinden biten her adımı okur ve sondaki yarım adımı yok sayar.
    private static List<ChecklistStep> ReadCompleteSteps(string json)
    {
        List<ChecklistStep> steps = [];
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json), isFinalBlock: false, state: default);

        while (reader.Read())
        {
            // Derinlik 2, "steps" dizisinin içindeki bir nesnedir.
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

using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;

// Translates between IDecisionClient and the Decisions API of OpenRouter.
public sealed class OpenRouterDecisionClient(HttpClient httpClient, string model) : IDecisionClient
{
    public async Task<DecisionResponse> GetDecisionAsync(
        DecisionRequest request, DecisionOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (request.Contents is { Count: > 0 })
        {
            throw new NotSupportedException("This client sends only the state, not images or other content.");
        }

        var body = new JsonObject
        {
            ["model"] = options?.ModelId ?? model,
            ["state"] = JsonSerializer.SerializeToNode(request.State),
            ["questions"] = new JsonObject(request.Questions.Select(question =>
                KeyValuePair.Create<string, JsonNode?>(question.Id, ToJson(question))))
        };

        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("decisions", body, cancellationToken);
        response.EnsureSuccessStatusCode();
        JsonElement json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);

        return new DecisionResponse([.. request.Questions.Select(question => ToAnswer(question, json.GetProperty("answers")))])
        {
            ModelId = json.GetProperty("model").GetString(),
            Usage = new UsageDetails { InputTokenCount = json.GetProperty("usage").GetProperty("input_tokens").GetInt64() }
        };
    }

    private static JsonObject ToJson(DecisionQuestion question)
    {
        string instructions = Text(question.Instructions);

        return question switch
        {
            // "noul" is the name of a yes/no question in this API.
            BinaryDecisionQuestion => new JsonObject { ["type"] = "noul", ["instructions"] = instructions },
            ChoiceDecisionQuestion choice => new JsonObject
            {
                ["type"] = "choice",
                ["instructions"] = instructions,
                ["criteria"] = new JsonObject(choice.Candidates.Select(candidate =>
                    KeyValuePair.Create<string, JsonNode?>(candidate.Id, Text(candidate.Description))))
            },
            ScoreDecisionQuestion score => new JsonObject
            {
                ["type"] = "score",
                ["instructions"] = instructions,
                ["criteria"] = new JsonArray([.. score.Levels.Select(level => $"{level.Id}: {Text(level.Description)}")])
            },
            _ => throw new NotSupportedException($"The question kind '{question.Kind}' is not supported.")
        };
    }

    private static DecisionAnswer ToAnswer(DecisionQuestion question, JsonElement answers)
    {
        JsonElement answer = answers.GetProperty(question.Id);

        return (question, answer.GetProperty("type").GetString()) switch
        {
            // The model can refuse a question. That is an answer too, not an error.
            (_, "refusal") => new UnansweredDecisionAnswer(question.Id, question.Kind) { Reason = DecisionUnansweredReason.Refusal },
            (BinaryDecisionQuestion, "noul") => new BinaryDecisionAnswer(question.Id, answer.GetProperty("noul").GetDouble()),
            (ChoiceDecisionQuestion choice, "choice") => new ChoiceDecisionAnswer(
                question.Id,
                answer.GetProperty("choice").GetString()!,
                [.. choice.Candidates.Select(candidate => Probability(answer, candidate.Id, candidate.Id))]),
            // The API numbers the levels: 0, 1, 2. We give them their own names back.
            (ScoreDecisionQuestion score, "score") => new ScoreDecisionAnswer(
                question.Id,
                answer.GetProperty("score").GetDouble(),
                [.. score.Levels.Select((level, index) => Probability(answer, $"{index}", level.Id))]),
            var (_, type) => throw new NotSupportedException($"The answer type '{type}' does not fit the question '{question.Id}'.")
        };
    }

    private static DecisionProbability Probability(JsonElement answer, string key, string id) =>
        new(id, answer.GetProperty("probabilities").GetProperty(key).GetDouble());

    private static string Text(IEnumerable<AIContent> contents) => string.Concat(contents.OfType<TextContent>());

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose()
    {
        // Nothing to do: the HttpClient belongs to IHttpClientFactory.
    }
}

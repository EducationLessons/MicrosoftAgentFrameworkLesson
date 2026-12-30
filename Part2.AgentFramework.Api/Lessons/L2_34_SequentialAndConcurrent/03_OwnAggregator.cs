// Kendi aggregator'ınız: üç agent'ın cevabını model değil, kod birleştirir ve kararı kod verir.

using System.Text.Json;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_34_SequentialAndConcurrent;

public static class OwnAggregator
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/own-aggregator", RunAsync);
    }

    private async static Task<IResult> RunAsync(string ad, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Her agent, Review record'una uyan bir JSON ile cevap verir. Böylece kod cevabı okuyabilir.
        var reviewers = Reviewers.Create(chatClient, ChatResponseFormat.ForJsonSchema<Review>());

        Workflow workflow = AgentWorkflowBuilder.BuildConcurrent(reviewers, Decide);

        return await TeamRunner.RunAsync(workflow, ad, cancellationToken) is { } run
            ? Results.Ok(run)
            : Results.Problem("Bir agent hata verdi.", statusCode: StatusCodes.Status502BadGateway);
    }

    // Normal kod, model yok: tek bir itiraz ilanı durdurmaya yeter.
    private static List<ChatMessage> Decide(IList<List<ChatMessage>> answers)
    {
        // Her agent için bir liste gelir. Listenin başında ilan, sonunda cevap vardır.
        string[] objections =
        [
            .. from answer in answers.Select(messages => messages[^1])
               orderby answer.AuthorName
               let review = JsonSerializer.Deserialize<Review>(answer.Text, JsonSerializerOptions.Web)
               where !review.Ok
               select $"{answer.AuthorName}: {review.Comment}"
        ];

        string decision = objections.Length == 0
            ? "İlanı yayınlayın."
            : $"İlanı henüz yayınlamayın. {string.Join(" ", objections)}";

        return [new ChatMessage(ChatRole.Assistant, decision)];
    }
}

using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_EvaluatingResponses;

public static class ComparePrompts
{
    private const string Rules = """
        You answer customers of an online shop. Use only these rules:
        - Returns: within 30 days from delivery, free. The refund takes up to 5 working days.
        - Standard shipping: 4.99 euros, free for orders over 50 euros. Delivery takes 2 to 4 working days.
        - Address change: within 2 hours after the order, on the page My Orders. After that, contact support.
        """;

    private const string ShortPrompt = Rules + "\nAnswer in as few words as possible.";
    private const string CompletePrompt = Rules + "\nAnswer in two or three short sentences. Include every detail of the rule you use.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-prompts", CompareAsync);
    }

    private static async Task<ComparePromptsResponse> CompareAsync(IChatClient chatClient, [FromKeyedServices(JudgeClient.Key)] IChatClient judge, CancellationToken cancellationToken)
    {
        // Only the prompt is different. The questions, the model and the judge stay the same.
        return new ComparePromptsResponse(
            await TestPromptAsync(ShortPrompt, chatClient, judge, cancellationToken),
            await TestPromptAsync(CompletePrompt, chatClient, judge, cancellationToken));
    }

    private static async Task<PromptResult> TestPromptAsync(string prompt, IChatClient chatClient, IChatClient judge, CancellationToken cancellationToken)
    {
        AnswerResult[] answers = await Task.WhenAll(ShopQuestions.All
            .Select(question => TestQuestionAsync(prompt, question, chatClient, judge, cancellationToken)));

        return new PromptResult(
            answers.Average(answer => answer.Score),
            answers.Count(answer => answer.Score is null),
            answers.Count(answer => answer.ContainsFact == true),
            answers);
    }

    private static async Task<AnswerResult> TestQuestionAsync(string prompt, ShopQuestion question, IChatClient chatClient, IChatClient judge, CancellationToken cancellationToken)
    {
        ChatResponse response = await chatClient.GetResponseAsync(
            [new(ChatRole.System, prompt), new(ChatRole.User, question.Question)], cancellationToken: cancellationToken);

        EvaluationResult check = await new FactEvaluator(question.Fact, maxWords: 40).EvaluateAsync(response, cancellationToken: cancellationToken);
        NumericMetric score = await AnswerJudge.ScoreAsync(question, response.Text, judge, cancellationToken);

        return new AnswerResult(response.Text, check.Get<BooleanMetric>(FactEvaluator.ContainsFact).Value, score.Value);
    }
}

public record ComparePromptsResponse(PromptResult ShortPrompt, PromptResult CompletePrompt);

public record PromptResult(double? AverageScore, int NotScored, int FactsFound, AnswerResult[] Answers);

public record AnswerResult(string Answer, bool? ContainsFact, double? Score);

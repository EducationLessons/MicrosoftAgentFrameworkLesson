// İki farklı prompt'u aynı sorularla test eder ve sonuçlarını puanlarla karşılaştırır.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithoutModel;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithJudge;

public static class ComparePrompts
{
    private const string Rules = """
        Bir çevrimiçi mağazanın müşterilerine cevap veriyorsun. Yalnızca şu kuralları kullan:
        - İade: teslimattan sonraki 30 gün içinde, ücretsiz. Para iadesi en fazla 5 iş günü sürer.
        - Standart kargo: 4,99 euro, 50 euronun üzerindeki siparişlerde ücretsiz. Teslimat 2 ile 4 iş günü sürer.
        - Adres değişikliği: siparişten sonraki 2 saat içinde, Siparişlerim sayfasından. Sonrasında destek ekibiyle iletişime geçilir.
        """;

    private const string ShortPrompt = Rules + "\nOlabildiğince az kelimeyle cevap ver.";
    private const string CompletePrompt = Rules + "\nİki ya da üç kısa cümleyle cevap ver. Kullandığın kuralın her ayrıntısını ekle.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-prompts", CompareAsync);
    }

    private async static Task<ComparePromptsResponse> CompareAsync(IChatClient chatClient, [FromKeyedServices(JudgeClient.Key)] IChatClient judge, CancellationToken cancellationToken)
    {
        // Yalnızca prompt farklıdır. Sorular, model ve hakem aynı kalır.
        return new ComparePromptsResponse(
            await TestPromptAsync(ShortPrompt, chatClient, judge, cancellationToken),
            await TestPromptAsync(CompletePrompt, chatClient, judge, cancellationToken));
    }

    private async static Task<PromptResult> TestPromptAsync(string prompt, IChatClient chatClient, IChatClient judge, CancellationToken cancellationToken)
    {
        AnswerResult[] answers = await Task.WhenAll(ShopQuestions.All
            .Select(question => TestQuestionAsync(prompt, question, chatClient, judge, cancellationToken)));

        return new PromptResult(
            answers.Average(answer => answer.Score),
            answers.Count(answer => answer.Score is null),
            answers.Count(answer => answer.ContainsFact == true),
            answers);
    }

    private async static Task<AnswerResult> TestQuestionAsync(string prompt, ShopQuestion question, IChatClient chatClient, IChatClient judge, CancellationToken cancellationToken)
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

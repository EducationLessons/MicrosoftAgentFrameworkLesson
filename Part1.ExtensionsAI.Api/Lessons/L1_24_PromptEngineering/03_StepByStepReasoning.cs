// Aynı soruyu önce "yalnızca sonucu yaz", sonra "adım adım çöz" talimatıyla sorar ve token'ları karşılaştırır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_24_PromptEngineering;

public static class StepByStepReasoning
{
    private const string AnswerOnly = "Yalnızca sonucu yaz. Açıklama ekleme.";

    private const string StepByStep = "Soruyu adım adım çöz. Her adımı ve sonucunu yaz. Son satıra yalnızca sonucu yaz.";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/step-by-step-reasoning", SolveAsync);
    }

    private async static Task<StepByStepReasoningResponse> SolveAsync(
        string question, string? model, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // model boşsa varsayılan model kullanılır. Böylece aynı soru başka bir modelle de denenebilir.
        var options = new ChatOptions { ModelId = model };

        StepResult answerOnly = await AskAsync(AnswerOnly);
        StepResult stepByStep = await AskAsync(StepByStep);

        return new StepByStepReasoningResponse(answerOnly, stepByStep);

        async Task<StepResult> AskAsync(string instruction)
        {
            ChatMessage[] messages =
            [
                new(ChatRole.System, instruction),
                new(ChatRole.User, question)
            ];

            ChatResponse response = await chatClient.GetResponseAsync(messages, options, cancellationToken);

            // ReasoningTokenCount, modelin göstermeden düşünürken harcadığı output token'larıdır.
            return new StepResult(response.Text, response.ModelId, response.Usage?.OutputTokenCount, response.Usage?.ReasoningTokenCount);
        }
    }
}

public record StepByStepReasoningResponse(StepResult AnswerOnly, StepResult StepByStep);

public record StepResult(string Answer, string? Model, long? OutputTokens, long? ReasoningTokens);

// Aynı soruyu düz bir chat çağrısına ve tool kullanan bir agent'a sorarak aradaki farkı gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_01_WhatAgentsAre;

public static class SameQuestion
{
    private const string Instructions = """
        Bir görev panosu konusunda yardım ediyorsun. Panoda ne olduğunu asla tahmin etme.
        Bir görev ancak başka bir görevi beklemiyorsa başlayabilir. Bekliyorsa o göreve de bak.
        Bir ya da iki kısa cümleyle cevap ver.
        """;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/same-question", AskBothAsync);
    }

    private async static Task<IResult> AskBothAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Düz chat çağrısı: modele bir istek, bir cevap.
        ChatResponse chat = await chatClient.GetResponseAsync(
            question, new ChatOptions { Instructions = Instructions }, cancellationToken);

        // Agent: aynı model ve talimatlar, ek olarak bir tool. Cevaba ulaşana kadar döngü içinde çalışır.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskBoardHelper",
                instructions: Instructions,
                tools: [AIFunctionFactory.Create(TaskBoard.GetTask)])
            .WithTelemetry();

        AgentResponse run = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Yanıt, döngüde olan her şeyi sırayla tutar.
        IEnumerable<AgentStep> steps = run.Messages.SelectMany(message => message.Contents).Select(Describe).OfType<AgentStep>();

        return Results.Ok(new SameQuestionResponse(chat.Text, run.Text, steps));
    }

    private static AgentStep? Describe(AIContent content) => content switch
    {
        FunctionCallContent call => new AgentStep($"Model {call.Name} istiyor", call.Arguments),
        FunctionResultContent result => new AgentStep("Tool sonuç döndürüyor", result.Result),
        TextContent => new AgentStep("Model cevabı yazıyor", null),
        _ => null
    };
}

public record SameQuestionResponse(string ChatAnswer, string AgentAnswer, IEnumerable<AgentStep> AgentSteps);

public record AgentStep(string Step, object? Detail);

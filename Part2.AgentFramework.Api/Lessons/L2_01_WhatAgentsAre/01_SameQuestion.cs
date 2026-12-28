using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_01_WhatAgentsAre;

public static class SameQuestion
{
    private const string Instructions = """
        You help with a task board. Never guess what is on the board.
        A task can start only when it waits for no other task. If it waits, look up that task too.
        Answer in one or two short sentences.
        """;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/same-question", AskBothAsync);
    }

    private static async Task<IResult> AskBothAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Plain chat call: one request to the model, one answer.
        ChatResponse chat = await chatClient.GetResponseAsync(
            question, new ChatOptions { Instructions = Instructions }, cancellationToken);

        // Agent: the same model and instructions, plus a tool. It works in a loop until it has an answer.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskBoardHelper",
                instructions: Instructions,
                tools: [AIFunctionFactory.Create(TaskBoard.GetTask)])
            .WithTelemetry();

        AgentResponse run = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // The response keeps everything that happened in the loop, in order.
        IEnumerable<AgentStep> steps = run.Messages.SelectMany(message => message.Contents).Select(Describe).OfType<AgentStep>();

        return Results.Ok(new SameQuestionResponse(chat.Text, run.Text, steps));
    }

    private static AgentStep? Describe(AIContent content) => content switch
    {
        FunctionCallContent call => new AgentStep($"Model asks for {call.Name}", call.Arguments),
        FunctionResultContent result => new AgentStep("Tool returns", result.Result),
        TextContent => new AgentStep("Model writes the answer", null),
        _ => null
    };
}

public record SameQuestionResponse(string ChatAnswer, string AgentAnswer, IEnumerable<AgentStep> AgentSteps);

public record AgentStep(string Step, object? Detail);

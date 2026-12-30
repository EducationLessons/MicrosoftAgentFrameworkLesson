// Her model çağrısını kaydeder: agent geçmişin ne kadarını ve hangi tool'ları görüyor?

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_35_Handoff;

public static class WhatEachAgentSees
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/what-each-agent-sees", AskAsync);
    }

    private async static Task<IResult> AskAsync(
        string message, HandoffToolCallFilteringBehavior filter, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var recorder = new RecordingChatClient(chatClient);
        var team = new SupportTeam(recorder);

        AIAgent supportDesk = AgentWorkflowBuilder.CreateHandoffBuilderWith(team.Triage)
            .WithHandoffs(team.Triage, [team.Orders, team.Refunds])
            .WithHandoff(team.Orders, team.Refunds, "Müşteri ayrıca iade istiyor.")
            // Sonraki agent'ın hangi tool çağrılarını göreceğini belirler. Varsayılan değer HandoffOnly'dir.
            .WithToolCallFilteringBehavior(filter)
            .Build()
            .AsAIAgent(name: "SupportDesk");

        AgentResponse response = await supportDesk.RunAsync(message, cancellationToken: cancellationToken);

        return AgentStep.HasError(response)
            ? Results.Problem("Destek masası cevap veremedi.", statusCode: StatusCodes.Status502BadGateway)
            : Results.Ok(new SeenByAgents(response.Text, recorder.Calls));
    }
}

// Agent'larla model arasında durur ve her model çağrısının içeriğini kaydeder.
internal sealed class RecordingChatClient(IChatClient innerClient) : DelegatingChatClient(innerClient)
{
    public List<ModelCall> Calls { get; } = [];

    // Handoff workflow'u agent'ları her zaman streaming ile çalıştırır, bu yüzden yalnızca bu metot override edilir.
    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        ChatMessage[] input = [.. messages];

        Calls.Add(new ModelCall(
            AIAgent.CurrentRunContext?.Agent.Name,
            [.. options?.Tools?.Select(tool => tool.Name) ?? []],
            [
                .. from message in input
                   from content in message.Contents
                   let text = AgentStep.Describe(content)
                   where text is not null
                   select $"{message.Role} {message.AuthorName}: {text}"
            ]));

        return base.GetStreamingResponseAsync(input, options, cancellationToken);
    }
}

public record SeenByAgents(string Answer, List<ModelCall> ModelCalls);

public record ModelCall(string? Agent, string[] Tools, string[] Messages);

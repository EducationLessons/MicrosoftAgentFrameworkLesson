// Agent'ın altındaki chat client middleware'i ile modele giden her çağrıyı gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.ChatLayer;

public static class EachModelCall
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/each-model-call", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        var modelCalls = new List<ModelCall>();

        // Middleware'i önce chat client'a ekle, agent'ı sonra bu client ile oluştur.
        IChatClient recordingClient = chatClient.AsBuilder()
            .Use(async (messages, options, next, token) =>
            {
                ChatMessage[] sent = [.. messages];
                modelCalls.Add(new ModelCall(options?.Instructions, [.. sent.Select(Describe)]));

                await next(sent, options, token);
            })
            .Build();

        AIAgent agent = CinemaAgent.Create(recordingClient).WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new EachModelCallResponse(response.Text, modelCalls));
    }

    // Mesajın rolünü ve içerik türlerini yazar, örneğin "user: TextContent".
    private static string Describe(ChatMessage message)
    {
        return $"{message.Role}: {string.Join(", ", message.Contents.Select(content => content.GetType().Name))}";
    }
}

public record EachModelCallResponse(string Answer, IReadOnlyList<ModelCall> ModelCalls);

public record ModelCall(string? Instructions, string[] Messages);

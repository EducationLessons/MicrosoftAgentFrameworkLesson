using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes;

public static class MessageRoles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/message-roles", RunAsync);
    }

    private static async Task<IResult> RunAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // The agent sends its instructions as the system message, so you do not add one yourself.
        AIAgent agent = chatClient
            .AsAIAgent(name: "TravelHelper", instructions: "Answer in one short sentence.")
            .WithTelemetry();

        // The role says who wrote each message. Here, two earlier messages come before the new question.
        List<ChatMessage> messages =
        [
            new(ChatRole.User, "I am going to Amsterdam in December with two small children."),
            new(ChatRole.Assistant, "That sounds fun! Pack warm clothes for everyone."),
            new(ChatRole.User, question)
        ];

        AgentResponse response = await agent.RunAsync(messages, cancellationToken: cancellationToken);

        // The answer comes back in the same type: a ChatMessage with a role and contents.
        messages.AddRange(response.Messages);

        return Results.Ok(messages.Select(message => new MessageInfo(message.Role.Value, message.AuthorName, message.Text)));
    }
}

public record MessageInfo(string Role, string? Author, string Text);

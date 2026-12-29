// Agent'a rolleriyle birlikte önceki mesajları da gönderir ve cevabı aynı listeye ekler.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes.Messages;

public static class MessageRoles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/message-roles", RunAsync);
    }

    private async static Task<IResult> RunAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Agent talimatlarını system mesajı olarak gönderir, bu yüzden siz ayrıca eklemezsiniz.
        AIAgent agent = chatClient
            .AsAIAgent(name: "TravelHelper", instructions: "Tek bir kısa cümleyle cevap ver.")
            .WithTelemetry();

        // Role, her mesajı kimin yazdığını söyler. Burada yeni sorudan önce iki eski mesaj gelir.
        List<ChatMessage> messages =
        [
            new(ChatRole.User, "Aralık ayında iki küçük çocukla Amsterdam'a gidiyorum."),
            new(ChatRole.Assistant, "Kulağa çok eğlenceli geliyor! Herkes için kalın giysiler alın."),
            new(ChatRole.User, question)
        ];

        AgentResponse response = await agent.RunAsync(messages, cancellationToken: cancellationToken);

        // Cevap aynı türde geri gelir: rolü ve içerikleri olan bir ChatMessage.
        messages.AddRange(response.Messages);

        return Results.Ok(messages.Select(message => new MessageInfo(message.Role.Value, message.AuthorName, message.Text)));
    }
}

public record MessageInfo(string Role, string? Author, string Text);

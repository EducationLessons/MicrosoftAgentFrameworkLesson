// Bir çalıştırmanın her adımını (tool isteği, sonucu ve cevap) yanıtın mesajlarından okur.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_04_ResponseAndMessageTypes.Responses;

public static class ResponseMessages
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/response-messages", RunAsync);
    }

    private async static Task<ResponseMessagesResult> RunAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Çalıştırmada birden fazla adım olsun diye agent'a bir tool verilir.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ShopAssistant",
                instructions: "Tek bir kısa cümleyle cevap ver. Çalışma saatlerini öğrenmek için tool'u kullan.",
                tools: [AIFunctionFactory.Create(GetOpeningHours)])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Messages, çalıştırmanın her adımını tutar. Text yalnızca metin parçalarını birleştirir.
        ResponseStep[] steps =
        [
            .. from message in response.Messages
               from content in message.Contents
               select new ResponseStep(message.Role.Value, message.AuthorName, content.GetType().Name, Describe(content))
        ];

        return new ResponseMessagesResult(response.Text, steps);
    }

    private static string GetOpeningHours(DayOfWeek day)
    {
        return day == DayOfWeek.Sunday ? "kapalı" : "09:00-18:00";
    }

    private static string? Describe(AIContent content)
    {
        return content switch
        {
            TextContent text => text.Text,
            FunctionCallContent call => $"{call.Name}({string.Join(", ", call.Arguments?.Values ?? [])})",
            FunctionResultContent result => result.Result?.ToString(),
            _ => null
        };
    }
}

public record ResponseMessagesResult(string Text, ResponseStep[] Steps);

public record ResponseStep(string Role, string? Author, string ContentType, string? Value);
